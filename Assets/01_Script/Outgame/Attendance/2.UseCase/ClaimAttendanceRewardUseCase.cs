// 재확인, 보상 구하기, 출석 기록, 재화 지급의 순서를 맡는 유스케이스
public class ClaimAttendanceRewardUseCase
{
    // 오늘 받을 수 있는지 매니저에 묻는다
    public bool CanExecute()
    {
        return AttendanceManager.Instance.CanClaimToday;
    }

    // 재확인 → 보상 먼저 구하기 → TryClaim → CurrencyManager.Add. 불가능하면 아무것도 바꾸지 않고 false
    public bool Execute()
    {
        // 1단계: 받을 수 없으면 아무것도 바꾸지 않는다
        if (!CanExecute())
        {
            return false;
        }

        // 2단계: 기록하기 전의 다음 칸 보상을 먼저 구한다
        AttendanceManager attendance = AttendanceManager.Instance;
        Currency reward = attendance.NextReward;

        // 3단계: 출석을 기록한다
        if (!attendance.TryClaim())
        {
            return false;
        }

        // 4단계: 재화를 지급한다
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
