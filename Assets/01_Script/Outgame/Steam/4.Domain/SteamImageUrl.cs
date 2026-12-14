using System;
using System.Globalization;

// 게임 app_id로 Steam CDN의 이미지 주소를 만든다
public static class SteamImageUrl
{
    // 상점 페이지 머리 이미지 (460×215)
    private const string HeaderUrlFormat = "https://cdn.cloudflare.steamstatic.com/steam/apps/{0}/header.jpg";

    public static string GetHeaderUrl(int appId)
    {
        if (appId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(appId), appId, "app_id는 1 이상이어야 합니다.");
        }

        return string.Format(CultureInfo.InvariantCulture, HeaderUrlFormat, appId);
    }
}
