using System;

// 공지 기능의 기획 값.
public static class NoticeSettings
{
    // 공지 목록을 서버에서 자동으로 다시 읽어 오는 간격
    public static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(5);
}
