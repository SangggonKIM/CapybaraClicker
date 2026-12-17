using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 플레이어 데이터를 서버에서 불러오고, 바뀐 데이터를 언제 서버에 저장할지 정하는 매니저.
// 젬 같은 하드 커런시는 바로 저장하고, 그 밖의 변경은 자동 저장 규칙(마지막 변경 3초 후, 최대 10초)에 따라 모아서 저장한다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;
    private readonly AutoSavePolicy _autoSavePolicy = new AutoSavePolicy();

    // 서버 저장 요청을 보내고 응답을 기다리는 중인지
    private bool _isSaving;

    // 보내는 중에 또 저장 요청이 왔는지(끝난 뒤 한 번 더 보낸다)
    private bool _hasPendingSave;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    // 서버에서 플레이어 데이터를 불러왔는지. 저장소는 로그인 토큰을 받는 LoadAsync에서 만들어지므로 그 전에는 false다
    public bool IsLoaded => _repository != null && _repository.IsLoaded;

    // 불러오기에 실패해 다시 시도하기 전에 몇 번째 재시도인지(1부터) 알린다
    public event Action<int> OnLoadRetrying;

    protected override void Awake()
    {
        base.Awake();

        // 저장소는 로그인 토큰이 있어야 만들 수 있으므로 LoadAsync에서 만든다
        DontDestroyOnLoad(gameObject);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        // 저장소 알림 구독을 해제한다
        UnbindRepository();
    }

    // 다 읽은 저장소를 매니저 저장소로 바꿔 끼우고, 기록된 변경을 받아 저장 시점을 정하도록 구독한다
    private void BindRepository(PlayerDataRepository repository)
    {
        // 1단계: 이전 저장소가 있으면(다시 로그인한 경우) 구독을 해제한다
        UnbindRepository();

        // 2단계: 새 저장소로 바꾸고 구독한다
        _repository = repository;
        _repository.OnCurrencyRecorded += HandleCurrencyRecorded;
        _repository.OnUpgradeRecorded += HandleUpgradeRecorded;
    }

    private void UnbindRepository()
    {
        // 저장소가 아직 없으면 할 일이 없다
        if (_repository == null)
        {
            return;
        }

        _repository.OnCurrencyRecorded -= HandleCurrencyRecorded;
        _repository.OnUpgradeRecorded -= HandleUpgradeRecorded;
    }

    private void Update()
    {
        // 자동 저장 규칙이 지금 저장하라고 할 때만 저장한다
        if (_autoSavePolicy.ShouldSave(Time.unscaledTime))
        {
            SaveNow();
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        // 모바일에서 앱이 내려가면(홈 버튼, 앱 전환) 다시 돌아온다는 보장이 없으므로 남은 변경을 바로 저장한다
        if (pauseStatus)
        {
            SaveIfDirty();
        }
    }

    private void OnApplicationQuit()
    {
        // 종료할 때 남은 변경을 저장한다. 프로세스가 먼저 끝나면 응답을 못 받을 수 있어 모바일에서는 위의 Pause가 주된 기회다
        SaveIfDirty();
    }

    private void SaveIfDirty()
    {
        // 저장되지 않은 변경이 있을 때만 자동 저장 시간을 기다리지 않고 바로 저장한다
        if (_autoSavePolicy.IsDirty)
        {
            SaveNow();
        }
    }

    private void HandleCurrencyRecorded(CurrencyType type)
    {
        // 1단계: 불러오기 전의 변경은 서버에 저장하지 않으므로 기록하지 않는다
        if (!IsLoaded)
        {
            return;
        }

        // 2단계: 하드 커런시는 기다리지 않고 바로 저장한다
        if (type.IsHardCurrency())
        {
            SaveNow();
            return;
        }

        // 3단계: 그 밖의 재화는 변경 시각만 기록해 자동 저장에 맡긴다
        _autoSavePolicy.NotifyChanged(Time.unscaledTime);
    }

    private void HandleUpgradeRecorded()
    {
        // 불러오기 전이 아니면 변경 시각만 기록해 자동 저장에 맡긴다
        if (IsLoaded)
        {
            _autoSavePolicy.NotifyChanged(Time.unscaledTime);
        }
    }

    private void SaveNow()
    {
        // 1단계: 이미 보내는 중이면 겹쳐 보내지 않고, 끝난 뒤 한 번 더 보내도록 표시만 한다
        if (_isSaving)
        {
            _hasPendingSave = true;
            return;
        }

        // 2단계: 보내는 중이 아니면 저장을 시작한다
        SaveSequentiallyAsync().Forget();
    }

    // 저장 요청을 한 번에 하나씩만 보낸다. 보내는 동안 또 저장 요청이 오면 끝난 뒤 최신 데이터로 한 번 더 보낸다.
    private async UniTaskVoid SaveSequentiallyAsync()
    {
        _isSaving = true;
        try
        {
            do
            {
                // 1단계: 이번에 보낼 내용에 지금까지의 변경이 모두 들어가므로, 대기 중인 요청과 더티 표시를 비운다
                _hasPendingSave = false;
                _autoSavePolicy.MarkSaved();

                // 2단계: 서버에 보내고 응답을 기다린다. SaveAsync는 첫 대기 전에 데이터를 직렬화하므로 표시한 시점과 보낸 내용이 같다
                bool isSaved = await _repository.SaveAsync();

                // 3단계: 저장에 실패하면 보낸 내용이 아직 서버에 없으므로 다시 더티로 표시해 자동 저장 규칙대로 다시 시도한다.
                // 젬 같은 하드 커런시도 바로 재시도하지 않고 같은 규칙(3초 뒤)을 따른다
                if (!isSaved && IsLoaded)
                {
                    _autoSavePolicy.NotifyChanged(Time.unscaledTime);
                }
            }
            while (_hasPendingSave);
        }
        finally
        {
            // 3단계: 예외가 나더라도 다음 저장이 막히지 않게 보내는 중 표시를 푼다
            _isSaving = false;
        }
    }

    // 로그인 토큰으로 서버에서 플레이어 데이터를 불러오고, 다시 보낼 만한 실패면 재시도 규칙대로 기다렸다 다시 시도한다.
    // 마지막 결과(성공 여부와 응답 코드)를 돌려준다. 기다리는 중에 취소되면 OperationCanceledException을 던진다.
    public async UniTask<PlayerDataLoadResult> LoadAsync(CancellationToken cancellationToken = default)
    {
        // 0단계: 로그인한 계정의 토큰으로 새 저장소를 만든다. 다 읽기 전에는 매니저 저장소로 넘기지 않는다
        string token = AccountManager.Instance.AccessToken;
        PlayerDataRepository repository = new PlayerDataRepository(token);

        // 1단계: 첫 요청을 보낸다
        PlayerDataLoadResult result = await repository.LoadAsync();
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
            result = await repository.LoadAsync();
        }

        // 5단계: 데이터를 모두 읽은 뒤 재화·업그레이드 매니저가 받아 갈 저장소로 넘긴다.
        // 실패했으면 IsLoaded가 false라 이 저장소는 서버에 저장하지 않는다
        BindRepository(repository);

        return result;
    }
}
