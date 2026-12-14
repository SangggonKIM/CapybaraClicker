using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// Steam TOP 5 조회 상태(불러오는 중인지, 마지막 결과, 아바타·게임 이미지)를 들고, 바뀌면 OnTop5Changed로 알리는 매니저
public class SteamManager : SingletonBehaviour<SteamManager>
{
    public const int MaxGameCount = 5;
    public const int MaxRecentCount = 3;

    [SerializeField] private string _serverUrl = "http://127.0.0.1:8000";

    private readonly Texture2D[] _gameTextures = new Texture2D[MaxGameCount];
    private readonly Texture2D[] _recentTextures = new Texture2D[MaxRecentCount];
    private ISteamRepository _repository;

    // 요청마다 1씩 늘린다. 늦게 도착한 이전 요청의 이미지를 버리는 데 쓴다.
    private int _requestVersion;

    // 요청을 보내고 응답을 기다리는 중인지
    public bool IsLoading { get; private set; }

    // 마지막으로 받은 결과. 아직 조회한 적이 없으면 null이다.
    public SteamTop5Result LastResult { get; private set; }

    // 프로필 사진. 아직 받지 못했거나 실패하면 null이다.
    public Texture2D AvatarTexture { get; private set; }

    public event Action OnTop5Changed;

    protected override void Awake()
    {
        base.Awake();

        // 저장소 구현체를 만들어 인터페이스로 들고 있는다
        _repository = new HttpSteamRepository(_serverUrl);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        // 받아 둔 텍스처를 메모리에서 지운다
        ReleaseImages();
    }

    // 순위(0부터)의 게임 이미지. 아직 받지 못했거나 실패하면 null이다.
    public Texture2D GetGameTexture(int index)
    {
        return index >= 0 && index < MaxGameCount ? _gameTextures[index] : null;
    }

    // 최근 2주 게임(0부터)의 이미지. 아직 받지 못했거나 실패하면 null이다.
    public Texture2D GetRecentGameTexture(int index)
    {
        return index >= 0 && index < MaxRecentCount ? _recentTextures[index] : null;
    }

    // Steam ID로 TOP 5를 요청한다. 이미 불러오는 중이면 무시한다.
    public async void RequestTop5(string steamId)
    {
        // 1단계: 겹친 요청을 막고, 이전 이미지를 지우고, 불러오는 중임을 알린다
        if (IsLoading)
        {
            return;
        }

        int version = ++_requestVersion;
        ReleaseImages();
        IsLoading = true;
        OnTop5Changed?.Invoke();

        // 2단계: 저장소에 요청한다 (async void라 예외는 여기서 실패 결과로 바꾼다)
        SteamTop5Result result;
        try
        {
            result = await _repository.GetTop5Async(steamId);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Steam TOP 5 요청 중 오류가 났습니다. {exception.Message}");
            result = SteamTop5Result.Failure(SteamTop5Result.NetworkErrorCode, "요청 중 오류가 났습니다.");
        }

        // 3단계: 기다리는 사이 매니저가 사라졌으면 아무것도 하지 않는다
        if (this == null)
        {
            return;
        }

        // 4단계: 결과를 저장하고 알린다 (글자는 이미지보다 먼저 보인다)
        LastResult = result;
        IsLoading = false;
        OnTop5Changed?.Invoke();

        // 5단계: 성공이면 이미지를 이어서 받는다
        if (result.IsSuccess)
        {
            LoadImagesAsync(version, result.Data);
        }
    }

    // 아바타, TOP 5 게임, 최근 게임 이미지를 동시에 받아 두고 알린다
    private async void LoadImagesAsync(int version, SteamTop5DTO data)
    {
        Texture2D avatar = null;
        Texture2D[] games = Array.Empty<Texture2D>();
        Texture2D[] recents = Array.Empty<Texture2D>();
        try
        {
            // 1단계: 세 종류의 이미지 요청을 한꺼번에 보낸다
            Task<Texture2D> avatarTask = _repository.GetImageAsync(data.avatar);
            Task<Texture2D[]> gamesTask = LoadHeadersAsync(data.top5_games?.ConvertAll(game => game.app_id), MaxGameCount);
            Task<Texture2D[]> recentsTask = LoadHeadersAsync(data.recent_games?.ConvertAll(game => game.app_id), MaxRecentCount);

            // 2단계: 모두 도착할 때까지 기다린다
            avatar = await avatarTask;
            games = await gamesTask;
            recents = await recentsTask;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Steam 이미지를 받는 중 오류가 났습니다. {exception.Message}");
        }

        // 3단계: 매니저가 사라졌거나 그사이 새 요청이 시작됐으면 받은 이미지를 버린다
        if (this == null || version != _requestVersion)
        {
            DestroyTexture(avatar);
            DestroyTextures(games);
            DestroyTextures(recents);
            return;
        }

        // 4단계: 이미지를 저장하고 알린다
        AvatarTexture = avatar;
        Array.Copy(games, _gameTextures, games.Length);
        Array.Copy(recents, _recentTextures, recents.Length);
        OnTop5Changed?.Invoke();
    }

    // app_id들의 머리 이미지를 최대 maxCount개까지 동시에 받는다. 실패한 칸은 null이다.
    private Task<Texture2D[]> LoadHeadersAsync(List<int> appIds, int maxCount)
    {
        int count = appIds == null ? 0 : Mathf.Min(appIds.Count, maxCount);
        Task<Texture2D>[] tasks = new Task<Texture2D>[count];
        for (int i = 0; i < count; i++)
        {
            tasks[i] = _repository.GetImageAsync(SteamImageUrl.GetHeaderUrl(appIds[i]));
        }

        return Task.WhenAll(tasks);
    }

    // 들고 있는 텍스처를 모두 지운다
    private void ReleaseImages()
    {
        DestroyTexture(AvatarTexture);
        AvatarTexture = null;
        DestroyTextures(_gameTextures);
        Array.Clear(_gameTextures, 0, _gameTextures.Length);
        DestroyTextures(_recentTextures);
        Array.Clear(_recentTextures, 0, _recentTextures.Length);
    }

    private static void DestroyTextures(Texture2D[] textures)
    {
        foreach (Texture2D texture in textures)
        {
            DestroyTexture(texture);
        }
    }

    private static void DestroyTexture(Texture2D texture)
    {
        if (texture != null)
        {
            Destroy(texture);
        }
    }
}
