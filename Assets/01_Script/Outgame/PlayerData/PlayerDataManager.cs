using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    // 서버에서 플레이어 데이터를 불러왔는지
    public bool IsLoaded => _repository.IsLoaded;

    // 불러오기에 실패해 다시 시도하기 전에 몇 번째 재시도인지(1부터) 알린다
    public event Action<int> OnLoadRetrying;

    protected override void Awake()
    {
        base.Awake();
        _repository = new PlayerDataRepository();

        DontDestroyOnLoad(gameObject);
    }

    // 서버에서 플레이어 데이터를 불러오고, 다시 보낼 만한 실패면 재시도 규칙대로 기다렸다 다시 시도한다.
    // 마지막 결과(성공 여부와 응답 코드)를 돌려준다. 기다리는 중에 취소되면 OperationCanceledException을 던진다.
    public async UniTask<PlayerDataLoadResult> LoadAsync(CancellationToken cancellationToken = default)
    {
        // 1단계: 첫 요청을 보낸다
        PlayerDataLoadResult result = await _repository.LoadAsync();
        int retryCount = 0;

        // 2단계: 실패했고 재시도 규칙이 허락하는 동안 반복한다
        while (!result.IsSuccess && ServerRetryPolicy.CanRetry(retryCount, result.StatusCode))
        {
            // 3단계: 몇 번째 재시도인지 알리고 그만큼 기다린다
            retryCount++;
            Debug.LogWarning($"플레이어 데이터 불러오기 실패(응답 코드 {result.StatusCode}), {retryCount}번째 재시도를 기다립니다.");
            OnLoadRetrying?.Invoke(retryCount);
            await UniTask.Delay(ServerRetryPolicy.GetDelay(retryCount), cancellationToken: cancellationToken);

            // 4단계: 다시 요청한다
            result = await _repository.LoadAsync();
        }

        return result;
    }
}
