using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 상태·시계·보상 표를 들고, 받을 수 있는지 알려 주고, 받으면 상태를 바꾸고 이벤트로 알리는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private const string LoginSceneName = "LoginScene";

    private IClock _clock;
    private IAttendanceRepository _repository;
    private AttendanceRecord _record;

    // 출석 상태가 바뀌면 구독자에게 알린다
    public event Action OnAttendanceChanged;

    // 지금 시계로 오늘 받을 수 있는지 (저장하지 않고 읽을 때마다 계산)
    public bool CanClaimToday => _record.CanClaim(_clock.Today);

    // 다음에 받을 칸의 일차
    public int NextDay => _record.NextDay;

    // 다음에 받을 칸의 보상
    public Currency NextReward => GetReward(NextDay);

    // base.Awake() 뒤에 보상 표를 검사하고 DeviceClock을 만든다
    protected override void Awake()
    {
        base.Awake();

        // 1단계: 보상 표가 연결되고 7칸인지 확인한다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceManager에 AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        _rewardTable.Validate();

        // 2단계: 시계를 만들고 한 번도 받지 않은 상태로 시작한다
        _clock = new DeviceClock();
        _record = new AttendanceRecord(0, null);

        // 3단계: 로그인한 이메일이 없으면 경고를 남기고 로그인 씬으로 돌아간다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 4단계: 이메일로 저장소를 만들고 저장된 상태를 불러온다
        _repository = new PlayerPrefsAttendanceRepository(email);
        _record = _repository.Load();
    }

    // 일차(1~7)의 보상
    public Currency GetReward(int day)
    {
        // 1단계: 일차가 범위 안인지 확인한다
        if (day < 1 || day > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"출석 칸의 일차는 1부터 {AttendanceRewardTableSO.DayCount}까지여야 합니다.");
        }

        // 2단계: 표의 (일차 - 1)번째 보상을 Currency로 바꿔 돌려준다
        return _rewardTable.Rewards[day - 1].ToCurrency();
    }

    // 지금 시계로 일차(1~7)의 칸 상태를 돌려준다
    public AttendanceSlotState GetSlotState(int day)
    {
        // 지금 시계의 오늘 날짜로 기록에 물어본다
        return _record.GetSlotState(day, _clock.Today);
    }

    // 받을 수 있으면 상태를 바꾸고 알린 뒤 true, 아니면 아무것도 바꾸지 않고 false
    public bool TryClaim()
    {
        // 1단계: 받을 수 없으면 아무것도 바꾸지 않는다
        DateTime today = _clock.Today;
        if (!_record.CanClaim(today))
        {
            return false;
        }

        // 2단계: 상태를 바꾸고 새 값을 저장한 뒤 구독자에게 알린다
        _record = _record.Claim(today);
        _repository.Save(_record);
        OnAttendanceChanged?.Invoke();
        return true;
    }
}
