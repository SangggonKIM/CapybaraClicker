using System;

// 받은 칸 수와 마지막 받은 날짜를 묶고, 오늘 받을 수 있는지 판단하고, 받은 뒤의 새 값을 만드는 값 타입
public readonly struct AttendanceRecord
{
    // 받은 칸 수 (0~AttendanceRewardTableSO.DayCount)
    public int ClaimedCount { get; }

    // 마지막으로 받은 날짜. 한 번도 받지 않았으면 null
    public DateTime? LastClaimDate { get; }

    // 다음에 받을 칸의 일차: 칸 수가 7이면 1, 아니면 칸 수 + 1
    public int NextDay => ClaimedCount == AttendanceRewardTableSO.DayCount ? 1 : ClaimedCount + 1;

    // 칸 수와 날짜가 맞는지 검사한다
    public AttendanceRecord(int claimedCount, DateTime? lastClaimDate)
    {
        // 1단계: 칸 수가 0부터 보상 표의 칸 수 사이인지 확인한다
        if (claimedCount < 0 || claimedCount > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0부터 {AttendanceRewardTableSO.DayCount}까지여야 합니다.");
        }

        // 2단계: 칸 수와 날짜가 짝이 맞는지 확인한다
        if (claimedCount == 0 && lastClaimDate.HasValue)
        {
            throw new ArgumentException($"받은 칸이 0칸이면 마지막 날짜가 없어야 합니다. 날짜: {lastClaimDate.Value:yyyy-MM-dd}", nameof(lastClaimDate));
        }

        if (claimedCount > 0 && !lastClaimDate.HasValue)
        {
            throw new ArgumentException($"받은 칸이 {claimedCount}칸이면 마지막 날짜가 있어야 합니다.", nameof(lastClaimDate));
        }

        // 3단계: 값을 저장한다
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate;
    }

    // 받을 수 있음 = 한 번도 받은 적 없음 또는 today.Date > 마지막 날짜.Date
    public bool CanClaim(DateTime today)
    {
        // 한 번도 받지 않았으면 받을 수 있고, 아니면 날짜만 비교한다
        return !LastClaimDate.HasValue || today.Date > LastClaimDate.Value.Date;
    }

    // 받은 뒤의 새 값(칸 수 NextDay, 마지막 날짜 today.Date)을 돌려준다. 7칸 상태에서는 칸 수 1이 된다. 원래 값은 바뀌지 않는다
    public AttendanceRecord Claim(DateTime today)
    {
        // 1단계: 받을 수 없으면 알린다
        if (!CanClaim(today))
        {
            throw new InvalidOperationException($"오늘은 출석 보상을 받을 수 없습니다. 오늘: {today:yyyy-MM-dd}, 마지막 날짜: {LastClaimDate:yyyy-MM-dd}");
        }

        // 2단계: 칸 수를 다음 칸으로 정하고 날짜는 오늘 날짜만 담은 새 값을 만든다
        return new AttendanceRecord(NextDay, today.Date);
    }

    // 일차(1~7)의 칸 상태를 today 기준으로 돌려준다
    public AttendanceSlotState GetSlotState(int day, DateTime today)
    {
        // 1단계: 일차가 범위 안인지 확인한다
        if (day < 1 || day > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"출석 칸의 일차는 1부터 {AttendanceRewardTableSO.DayCount}까지여야 합니다.");
        }

        bool canClaim = CanClaim(today);

        // 2단계: 7칸이면 새 주기를 받을 수 있을 때만 1일차가 Ready이고, 오늘 받았으면 모두 Claimed다
        if (ClaimedCount == AttendanceRewardTableSO.DayCount)
        {
            if (!canClaim)
            {
                return AttendanceSlotState.Claimed;
            }

            return day == 1 ? AttendanceSlotState.Ready : AttendanceSlotState.Pending;
        }

        // 3단계: 받은 칸은 Claimed, 다음 칸은 오늘 받을 수 있을 때 Ready, 나머지는 Pending이다
        if (day <= ClaimedCount)
        {
            return AttendanceSlotState.Claimed;
        }

        return day == ClaimedCount + 1 && canClaim ? AttendanceSlotState.Ready : AttendanceSlotState.Pending;
    }
}
