using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

// 출석 상태·시계·보상 표를 들고, 받을 수 있는지 알려 주고, 받으면 상태를 바꾸고 이벤트로 알리는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 서버 표를 못 받을 때 대신 쓰는 기본 보상 표
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // true면 서버에서 보상 표를 받아 쓰고, false면 SO 표만 쓴다
    [SerializeField] private bool _useServerTable = true;

    [SerializeField] private string _tableUrl = "http://localhost:8000/tables/attendance_reward";

    private const string LoginSceneName = "LoginScene";

    private IClock _clock;
    private IAttendanceRepository _repository;
    private AttendanceRecord _record;

    // 지금 쓰는 보상 7칸 (처음엔 SO 값, 서버 표를 받으면 서버 값)
    private Currency[] _rewards;

    // 출석 상태가 바뀌면 구독자에게 알린다
    public event Action OnAttendanceChanged;

    // 보상 표가 서버 값으로 바뀌면 구독자에게 알린다
    public event Action OnRewardTableChanged;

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

        // 2단계: SO 표로 보상 7칸을 먼저 채운다(서버 표가 오기 전에도 UI가 쓸 수 있게)
        _rewards = new Currency[AttendanceRewardTableSO.DayCount];
        for (int i = 0; i < _rewards.Length; i++)
        {
            _rewards[i] = _rewardTable.Rewards[i].ToCurrency();
        }

        // 3단계: 시계를 만들고 한 번도 받지 않은 상태로 시작한다
        _clock = new DeviceClock();
        _record = new AttendanceRecord(0, null);

        // 4단계: 로그인한 이메일이 없으면 경고를 남기고 로그인 씬으로 돌아간다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 5단계: 이메일로 저장소를 만들고 저장된 상태를 불러온다
        _repository = new PlayerPrefsAttendanceRepository(email);
        _record = _repository.Load();

        // 6단계: 서버 표를 쓰도록 했으면 기다리지 않고 받기 시작한다
        if (_useServerTable)
        {
            LoadServerTableAsync();
        }
    }

    // 서버에서 보상 표를 받아 SO 표 대신 쓴다. 실패하면 경고만 남기고 SO 표를 그대로 쓴다.
    private async void LoadServerTableAsync()
    {
        try
        {
            // 1단계: 서버에 보상 표를 요청한다
            using UnityWebRequest request = UnityWebRequest.Get(_tableUrl);
            await request.SendWebRequest();

            // 2단계: 기다리는 사이 매니저가 사라졌으면 아무것도 하지 않는다
            if (this == null)
            {
                return;
            }

            // 3단계: 요청이 실패했으면 SO 표를 그대로 쓴다
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"출석 보상 표 요청에 실패해 SO 표를 씁니다. {request.error}");
                return;
            }

            // 4단계: JSON을 DTO로 읽고 올바른 7칸인지 확인한다
            AttendanceRewardTableDTO table =
                JsonUtility.FromJson<AttendanceRewardTableDTO>(request.downloadHandler.text);
            if (table == null)
            {
                Debug.LogWarning("서버 출석 보상 표를 읽지 못해 SO 표를 씁니다.");
                return;
            }

            if (!table.TryToCurrencies(out Currency[] serverRewards, out string error))
            {
                Debug.LogWarning($"서버 출석 보상 표가 올바르지 않아 SO 표를 씁니다. {error}");
                return;
            }

            // 5단계: 서버 표로 바꾸고 구독자에게 알린다
            _rewards = serverRewards;
            OnRewardTableChanged?.Invoke();
        }
        catch (Exception exception)
        {
            // async void에서 예외가 밖으로 새지 않게 막고 SO 표를 그대로 쓴다
            Debug.LogWarning($"출석 보상 표를 받는 중 오류가 나 SO 표를 씁니다. {exception.Message}");
        }
    }

    // 일차(1~7)의 보상
    public Currency GetReward(int day)
    {
        // 1단계: 일차가 범위 안인지 확인한다
        if (day < 1 || day > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day,
                $"출석 칸의 일차는 1부터 {AttendanceRewardTableSO.DayCount}까지여야 합니다.");
        }

        // 2단계: 지금 쓰는 표의 (일차 - 1)번째 보상을 돌려준다
        return _rewards[day - 1];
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
