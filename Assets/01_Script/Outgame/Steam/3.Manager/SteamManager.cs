using System;
using UnityEngine;

// Steam TOP 5 조회 상태(불러오는 중인지, 마지막 결과)를 들고, 바뀌면 OnTop5Changed로 알리는 매니저
public class SteamManager : SingletonBehaviour<SteamManager>
{
    [SerializeField] private string _serverUrl = "http://127.0.0.1:8000";

    private ISteamRepository _repository;

    // 요청을 보내고 응답을 기다리는 중인지
    public bool IsLoading { get; private set; }

    // 마지막으로 받은 결과. 아직 조회한 적이 없으면 null이다.
    public SteamTop5Result LastResult { get; private set; }

    public event Action OnTop5Changed;

    protected override void Awake()
    {
        base.Awake();

        // 저장소 구현체를 만들어 인터페이스로 들고 있는다
        _repository = new HttpSteamRepository(_serverUrl);
    }

    // Steam ID로 TOP 5를 요청한다. 이미 불러오는 중이면 무시한다.
    public async void RequestTop5(string steamId)
    {
        // 1단계: 겹친 요청을 막고 불러오는 중임을 알린다
        if (IsLoading)
        {
            return;
        }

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

        // 4단계: 결과를 저장하고 알린다
        LastResult = result;
        IsLoading = false;
        OnTop5Changed?.Invoke();
    }
}
