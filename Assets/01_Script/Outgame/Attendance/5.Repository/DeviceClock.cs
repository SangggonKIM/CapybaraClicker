using System;

// 기기 현지 날짜를 돌려주는 시계
public class DeviceClock : IClock
{
    // 기기 현지 날짜 (시각 없음)
    public DateTime Today => DateTime.Now.Date;
}
