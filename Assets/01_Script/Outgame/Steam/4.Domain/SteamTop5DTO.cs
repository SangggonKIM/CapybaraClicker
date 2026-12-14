using System;
using System.Collections.Generic;

// 서버가 주는 플레이 시간 순위 게임 하나의 JSON 모양 (JsonUtility가 채우므로 필드 이름이 JSON 키와 같아야 한다)
[Serializable]
public class SteamGameDTO
{
    public int rank;
    public int app_id;
    public string name;
    public float playtime_hours;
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
}

// 서버가 주는 오류 응답의 JSON 모양 (error_code: INVALID_STEAM_ID, USER_NOT_FOUND, PRIVATE_PROFILE, STEAM_API_ERROR)
[Serializable]
public class SteamErrorDTO
{
    public bool success;
    public string error_code;
    public string message;
}
