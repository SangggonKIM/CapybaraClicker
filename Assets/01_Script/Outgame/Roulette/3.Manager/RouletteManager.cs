using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 룰렛 칸 표·시계·기록을 들고, 남은 횟수를 알려 주고, 돌리면 기록을 바꿔 저장하고 이벤트로 알리는 매니저
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private RouletteTableSO _table;

    private IClock _clock;
    private IRouletteRepository _repository;
    private RouletteRecord _record;

    // 룰렛 기록이 바뀌면 구독자에게 알린다
    public event Action OnRouletteChanged;

    // 칸 표가 조건을 모두 지키는지. 거짓이면 돌릴 수 없다
    public bool IsTableValid { get; private set; }

    // 칸 표 (회전 시간, 가중치 합, 뽑기)
    public RouletteTableSO Table => _table;

    // 지금 시계로 오늘 남은 횟수 (저장하지 않고 읽을 때마다 계산)
    public int RemainingCount => _record.GetRemaining(_clock.Today);

    // 지금 시계로 돌릴 수 있는지 = 칸 표가 올바르고 남은 횟수가 1 이상
    public bool CanSpin => IsTableValid && _record.CanSpin(_clock.Today);

    // base.Awake() 뒤에 칸 표를 검사하고, 시계를 만들고, 로그인한 계정의 기록을 불러온다
    protected override void Awake()
    {
        base.Awake();

        // 1단계: 시계를 만들고 한 번도 돌리지 않은 기록으로 시작한다
        _clock = new DeviceClock();
        _record = new RouletteRecord(0, null);

        // 2단계: 칸 표가 없거나 조건을 어기면 오류 로그를 남기고 돌리기만 막는다
        IsTableValid = ValidateTable();

        // 3단계: 로그인한 이메일이 없으면 경고를 남기고 로그인 씬으로 돌아간다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 4단계: 이메일로 저장소를 만들고 저장된 기록을 불러온다
        _repository = new PlayerPrefsRouletteRepository(email);
        _record = _repository.Load();
    }

    // 칸 표를 검사해 어긴 내용을 오류 로그로 남기고, 올바른지 돌려준다
    private bool ValidateTable()
    {
        // 1단계: 칸 표가 연결되지 않았으면 올바르지 않다
        if (_table == null)
        {
            Debug.LogError("RouletteManager에 RouletteTableSO가 연결되지 않았습니다.", this);
            return false;
        }

        // 2단계: 어긴 조건을 한 줄씩 남긴다
        var errors = _table.Validate();
        foreach (string error in errors)
        {
            Debug.LogError($"[룰렛 칸 표 오류] {error}", _table);
        }

        return errors.Count == 0;
    }

    // 칸 번호(0~5)의 기획 값
    public RouletteSlot GetSlot(int index)
    {
        // 칸 번호가 표 안인지 확인하고 돌려준다
        if (_table == null || index < 0 || index >= _table.Slots.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "룰렛 칸 번호가 칸 표 밖입니다.");
        }

        return _table.Slots[index];
    }

    // 돌릴 수 있으면 기록을 바꿔 저장하고 알린 뒤 true, 아니면 아무것도 바꾸지 않고 false
    public bool TrySpin()
    {
        // 1단계: 저장소가 없거나 돌릴 수 없으면 아무것도 바꾸지 않는다
        DateTime today = _clock.Today;
        if (_repository == null || !IsTableValid || !_record.CanSpin(today))
        {
            return false;
        }

        // 2단계: 기록을 새 값으로 바꾸고 저장한 뒤 구독자에게 알린다
        _record = _record.Spin(today);
        _repository.Save(_record);
        OnRouletteChanged?.Invoke();
        return true;
    }
}
