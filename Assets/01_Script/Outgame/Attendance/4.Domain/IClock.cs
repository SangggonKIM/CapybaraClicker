using System;

// 오늘 날짜를 돌려주는 시계 약속
public interface IClock
{
    // 오늘 날짜 (시각 없음)
    DateTime Today { get; }
}
