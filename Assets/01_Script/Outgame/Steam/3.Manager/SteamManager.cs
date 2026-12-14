using System;
using System.Threading.Tasks;
using UnityEngine;

// Steam TOP 5 조회 상태(불러오는 중인지, 마지막 결과, 아바타·게임 이미지)를 들고, 바뀌면 OnTop5Changed로 알리는 매니저
public class SteamManager : SingletonBehaviour<SteamManager>
{
    private const int MaxGameCount = 5;

    [SerializeField] private string _serverUrl = "http://127.0.0.1:8000";

    private readonly Texture2D[] _gameTextures = new Texture2D[MaxGameCount];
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

    // 아바타와 게임 이미지를 동시에 받아 두고 알린다
    private async void LoadImagesAsync(int version, SteamTop5DTO data)
    {
        Texture2D avatar = null;
        Texture2D[] games = Array.Empty<Texture2D>();
        try
        {
            // 1단계: 아바타와 게임 이미지 요청을 한꺼번에 보낸다
            Task<Texture2D> avatarTask = _repository.GetImageAsync(data.avatar);
            int count = Mathf.Min(data.top5_games.Count, MaxGameCount);
            Task<Texture2D>[] gameTasks = new Task<Texture2D>[count];
            for (int i = 0; i < count; i++)
            {
                gameTasks[i] = _repository.GetImageAsync(SteamImageUrl.GetHeaderUrl(data.top5_games[i].app_id));
            }

            // 2단계: 모두 도착할 때까지 기다린다
            avatar = await avatarTask;
            games = await Task.WhenAll(gameTasks);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Steam 이미지를 받는 중 오류가 났습니다. {exception.Message}");
        }

        // 3단계: 매니저가 사라졌거나 그사이 새 요청이 시작됐으면 받은 이미지를 버린다
        if (this == null || version != _requestVersion)
        {
            DestroyTexture(avatar);
            foreach (Texture2D texture in games)
            {
                DestroyTexture(texture);
            }

            return;
        }

        // 4단계: 이미지를 저장하고 알린다
        AvatarTexture = avatar;
        for (int i = 0; i < games.Length; i++)
        {
            _gameTextures[i] = games[i];
        }

        OnTop5Changed?.Invoke();
    }

    // 들고 있는 텍스처를 모두 지운다
    private void ReleaseImages()
    {
        DestroyTexture(AvatarTexture);
        AvatarTexture = null;
        for (int i = 0; i < MaxGameCount; i++)
        {
            DestroyTexture(_gameTextures[i]);
            _gameTextures[i] = null;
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
