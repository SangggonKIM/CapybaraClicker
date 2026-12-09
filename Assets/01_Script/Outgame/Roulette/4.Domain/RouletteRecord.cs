using System;

// 그날 돌린 횟수와 마지막으로 돌린 날짜를 묶고, 남은 횟수를 계산하고, 돌린 뒤의 새 값을 만드는 값 타입
public readonly struct RouletteRecord
{
    // 하루에 돌릴 수 있는 횟수
    public const int DailySpinLimit = 3;

    // 마지막으로 돌린 날에 돌린 횟수 (0~DailySpinLimit)
    public int SpinCount { get; }

    // 마지막으로 돌린 날짜. 한 번도 돌리지 않았으면 null
    public DateTime? LastSpinDate { get; }

    // 돌린 횟수와 날짜가 맞는지 검사한다
    public RouletteRecord(int spinCount, DateTime? lastSpinDate)
    {
        // 1단계: 돌린 횟수가 0부터 하루 횟수 사이인지 확인한다
        if (spinCount < 0 || spinCount > DailySpinLimit)
        {
            throw new ArgumentOutOfRangeException(nameof(spinCount), spinCount, $"돌린 횟수는 0부터 {DailySpinLimit}까지여야 합니다.");
        }

        // 2단계: 돌린 횟수와 날짜가 짝이 맞는지 확인한다
        if (spinCount == 0 && lastSpinDate.HasValue)
        {
            throw new ArgumentException($"돌린 횟수가 0이면 마지막 날짜가 없어야 합니다. 날짜: {lastSpinDate.Value:yyyy-MM-dd}", nameof(lastSpinDate));
        }

        if (spinCount > 0 && !lastSpinDate.HasValue)
        {
            throw new ArgumentException($"돌린 횟수가 {spinCount}이면 마지막 날짜가 있어야 합니다.", nameof(lastSpinDate));
        }

        // 3단계: 날짜는 시각 없이 저장한다
        SpinCount = spinCount;
        LastSpinDate = lastSpinDate?.Date;
    }

    // 오늘 남은 횟수: 새 날이면 DailySpinLimit, 아니면 DailySpinLimit - 돌린 횟수
    public int GetRemaining(DateTime today)
    {
        // 새 날이면 이월 없이 하루 횟수 전부를 돌려준다
        return IsNewDay(today) ? DailySpinLimit : DailySpinLimit - SpinCount;
    }

    // 오늘 돌릴 수 있는지 = 남은 횟수가 1 이상
    public bool CanSpin(DateTime today)
    {
        return GetRemaining(today) > 0;
    }

    // 돌린 뒤의 새 값을 돌려준다. 돌릴 수 없으면 예외를 던진다. 원래 값은 바뀌지 않는다
    public RouletteRecord Spin(DateTime today)
    {
        // 1단계: 남은 횟수가 없으면 돌릴 수 없다
        if (!CanSpin(today))
        {
            throw new InvalidOperationException($"오늘은 룰렛을 더 돌릴 수 없습니다. 오늘: {today:yyyy-MM-dd}, 마지막 날짜: {LastSpinDate:yyyy-MM-dd}, 돌린 횟수: {SpinCount}");
        }

        // 2단계: 새 날이면 1번째, 아니면 돌린 횟수 + 1
        int newCount = IsNewDay(today) ? 1 : SpinCount + 1;

        // 3단계: 시계를 뒤로 돌린 날에 돌려도 마지막 날짜가 뒤로 가지 않게 더 늦은 날짜를 남긴다
        DateTime newDate = LastSpinDate.HasValue && LastSpinDate.Value > today.Date ? LastSpinDate.Value : today.Date;
        return new RouletteRecord(newCount, newDate);
    }

    // 새 날 = 한 번도 돌린 적 없음 또는 오늘 > 마지막으로 돌린 날짜 (날짜만 비교)
    private bool IsNewDay(DateTime today)
    {
        return !LastSpinDate.HasValue || today.Date > LastSpinDate.Value;
    }
}
