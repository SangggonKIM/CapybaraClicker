using System;
using System.Collections.Generic;

// 플레이 시간 막대 차트의 막대 길이(0~1)를 정한다. 가장 긴 시간이 1이다.
public static class SteamPlaytimeChart
{
    // 시간이 있으면 너무 짧아도 보이도록 하는 가장 짧은 막대 비율
    public const float MinVisibleRatio = 0.03f;

    // 목록에서 가장 긴 플레이 시간. 목록이 비었으면 0이다.
    public static float GetMaxHours(IReadOnlyList<SteamGameDTO> games)
    {
        float max = 0f;
        if (games == null)
        {
            return max;
        }

        foreach (SteamGameDTO game in games)
        {
            if (game != null && game.playtime_hours > max)
            {
                max = game.playtime_hours;
            }
        }

        return max;
    }

    // 가장 긴 시간에 대한 비율. 시간이 0 이하이거나 기준이 없으면 0이다.
    public static float GetRatio(float hours, float maxHours)
    {
        // 1단계: 그릴 것이 없으면 0이다
        if (float.IsNaN(hours) || float.IsNaN(maxHours) || hours <= 0f || maxHours <= 0f)
        {
            return 0f;
        }

        // 2단계: 비율을 0~1로 자르고, 너무 짧으면 최소 길이로 올린다
        float ratio = Math.Min(hours / maxHours, 1f);
        return Math.Max(ratio, MinVisibleRatio);
    }
}
