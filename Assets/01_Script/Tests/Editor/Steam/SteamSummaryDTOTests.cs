using System;
using NUnit.Framework;
using UnityEngine;

// 요약 카드(summary)와 최근 2주 플레이(recent_games) 필드를 읽는 규칙과 날짜 표시를 확인하는 테스트.
public class SteamSummaryDTOTests
{
    private const float HoursTolerance = 0.001f;

    private const string FullJson =
        "{\"success\":true,\"nickname\":\"Lime\",\"total_games\":184,\"top5_games\":[]," +
        "\"summary\":{\"total_playtime_hours\":1569.8,\"played_games\":145,\"unplayed_games\":37}," +
        "\"recent_games\":[" +
        "{\"app_id\":4150720,\"name\":\"Drunken Goddess Reflux\",\"playtime_2weeks_hours\":2.4,\"last_played\":\"2026-12-13\"}," +
        "{\"app_id\":960170,\"name\":\"DJMAX RESPECT V\",\"playtime_2weeks_hours\":0.1,\"last_played\":\"2026-12-13\"}]}";

    [Test]
    public void 요약_값을_읽는다()
    {
        // 실행: 요약이 들어 있는 응답을 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(FullJson);

        // 확인: 세 값이 그대로 담겨야 한다.
        Assert.That(result.summary.total_playtime_hours, Is.EqualTo(1569.8f).Within(HoursTolerance));
        Assert.That(result.summary.played_games, Is.EqualTo(145));
        Assert.That(result.summary.unplayed_games, Is.EqualTo(37));
    }

    [Test]
    public void 최근_2주_게임을_순서대로_읽는다()
    {
        // 실행: 최근 게임이 들어 있는 응답을 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(FullJson);

        // 확인: 서버가 준 순서대로 담겨야 한다.
        Assert.That(result.recent_games, Has.Count.EqualTo(2));
        Assert.That(result.recent_games[0].app_id, Is.EqualTo(4150720));
        Assert.That(result.recent_games[0].name, Is.EqualTo("Drunken Goddess Reflux"));
        Assert.That(result.recent_games[0].playtime_2weeks_hours, Is.EqualTo(2.4f).Within(HoursTolerance));
        Assert.That(result.recent_games[0].last_played, Is.EqualTo("2026-12-13"));
        Assert.That(result.recent_games[1].name, Is.EqualTo("DJMAX RESPECT V"));
    }

    [Test]
    public void 새_필드가_없는_예전_응답도_읽힌다()
    {
        // 준비: summary와 recent_games가 없는 예전 서버 응답을 만든다.
        string json = "{\"success\":true,\"nickname\":\"Lime\",\"total_games\":184,\"top5_games\":[]}";

        // 실행: 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(json);

        // 확인: 예외 없이 요약은 0, 최근 게임은 비어 있어야 한다.
        Assert.That(result.summary, Is.Not.Null);
        Assert.That(result.summary.played_games, Is.EqualTo(0));
        Assert.That(result.recent_games, Is.Null.Or.Empty);
    }

    [TestCase("2026-12-14", "오늘")]
    [TestCase("2026-12-13", "어제")]
    [TestCase("2026-12-12", "2일 전")]
    [TestCase("2026-11-30", "14일 전")]
    [TestCase("2026-12-15", "오늘")]
    [TestCase("2026/12/13", "")]
    [TestCase("", "")]
    [TestCase(null, "")]
    public void 마지막_플레이_날짜를_오늘_기준_상대_날짜로_바꾼다(string lastPlayed, string expected)
    {
        // 준비: 날짜가 든 최근 게임과 오늘(2026-12-14 오후)을 정한다.
        SteamRecentGameDTO game = new SteamRecentGameDTO { last_played = lastPlayed };
        DateTime today = new DateTime(2026, 12, 14, 15, 30, 0);

        // 실행·확인: 시각과 상관없이 날짜 차이로 문구가 정해져야 한다.
        Assert.That(game.GetLastPlayedLabel(today), Is.EqualTo(expected));
    }

    [Test]
    public void 자정을_넘기면_어제가_된다()
    {
        // 준비: 어제 밤에 한 게임과 오늘 0시 직후를 정한다.
        SteamRecentGameDTO game = new SteamRecentGameDTO { last_played = "2026-12-13" };
        DateTime justAfterMidnight = new DateTime(2026, 12, 14, 0, 0, 1);

        // 실행·확인: 어제여야 한다.
        Assert.That(game.GetLastPlayedLabel(justAfterMidnight), Is.EqualTo("어제"));
    }
}
