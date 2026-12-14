using System;
using System.Collections.Generic;
using System.Globalization;

// 서버가 주는 플레이 시간 순위 게임 하나의 JSON 모양 (JsonUtility가 채우므로 필드 이름이 JSON 키와 같아야 한다)
[Serializable]
public class SteamGameDTO
{
    public int rank;
    public int app_id;
    public string name;
    public float playtime_hours;
}

// 서버가 주는 최근 2주 플레이 게임 하나의 JSON 모양 (last_played는 "yyyy-MM-dd")
[Serializable]
public class SteamRecentGameDTO
{
    public int app_id;
    public string name;
    public float playtime_2weeks_hours;
    public string last_played;

    // 마지막 플레이 날짜를 오늘 기준 "오늘", "어제", "N일 전"으로 바꾼다. 읽을 수 없으면 빈 문자열이다.
    public string GetLastPlayedLabel(DateTime today)
    {
        // 1단계: 날짜를 읽지 못하면 아무것도 보이지 않는다
        if (!DateTime.TryParseExact(last_played, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return string.Empty;
        }

        // 2단계: 오늘과의 날 수 차이로 문구를 고른다 (서버 시계가 앞서 미래 날짜가 와도 오늘로 본다)
        int days = (today.Date - date.Date).Days;
        if (days <= 0)
        {
            return "오늘";
        }

        return days == 1 ? "어제" : $"{days}일 전";
    }
}

// 서버가 주는 요약 카드 값의 JSON 모양 (방치형 앱은 빠진 값이다)
[Serializable]
public class SteamSummaryDTO
{
    public float total_playtime_hours;
    public int played_games;
    public int unplayed_games;
}

// 서버가 주는 Steam 플레이 시간 TOP 5 성공 응답의 JSON 모양
[Serializable]
public class SteamTop5DTO
{
    public bool success;
    public string steam_id;
    public string nickname;
    public string avatar;
    public int total_games;
    public List<SteamGameDTO> top5_games;
    public SteamSummaryDTO summary;
    public List<SteamRecentGameDTO> recent_games;
}

// 서버가 주는 오류 응답의 JSON 모양 (error_code: INVALID_STEAM_ID, USER_NOT_FOUND, PRIVATE_PROFILE, STEAM_API_ERROR)
[Serializable]
public class SteamErrorDTO
{
    public bool success;
    public string error_code;
    public string message;
}
