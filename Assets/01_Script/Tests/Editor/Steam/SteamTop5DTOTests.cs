using NUnit.Framework;
using UnityEngine;

// 서버의 Steam TOP 5 응답 JSON이 JsonUtility로 DTO에 제대로 담기는지 확인하는 테스트.
// JSON 문자열은 실제 서버(steam-server)가 돌려준 응답을 그대로 옮겼다.
public class SteamTop5DTOTests
{
    private const string SuccessJson =
        "{\"success\":true,\"steam_id\":\"76561198106884475\",\"nickname\":\"Lime\"," +
        "\"avatar\":\"https://avatars.steamstatic.com/13620134157126f6b3f3f8675334c59775cf2464_full.jpg\"," +
        "\"total_games\":184,\"top5_games\":[" +
        "{\"rank\":1,\"app_id\":578080,\"name\":\"PUBG: BATTLEGROUNDS\",\"playtime_hours\":241.1}," +
        "{\"rank\":2,\"app_id\":3419430,\"name\":\"Bongo Cat\",\"playtime_hours\":205.7}," +
        "{\"rank\":3,\"app_id\":440,\"name\":\"Team Fortress 2\",\"playtime_hours\":178.2}," +
        "{\"rank\":4,\"app_id\":271590,\"name\":\"Grand Theft Auto V Legacy\",\"playtime_hours\":113.7}," +
        "{\"rank\":5,\"app_id\":389730,\"name\":\"TEKKEN 7\",\"playtime_hours\":89.8}]}";

    private const string NotFoundJson =
        "{\"success\":false,\"error_code\":\"USER_NOT_FOUND\",\"message\":\"Steam 유저를 찾을 수 없습니다.\"}";

    private const float HoursTolerance = 0.001f;

    [Test]
    public void 성공_응답의_프로필_값을_읽는다()
    {
        // 실행: 실제 성공 응답을 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(SuccessJson);

        // 확인: 프로필과 보유 게임 수가 그대로 담겨야 한다.
        Assert.That(result.success, Is.True);
        Assert.That(result.steam_id, Is.EqualTo("76561198106884475"));
        Assert.That(result.nickname, Is.EqualTo("Lime"));
        Assert.That(result.avatar, Does.StartWith("https://avatars.steamstatic.com/").And.EndWith("_full.jpg"));
        Assert.That(result.total_games, Is.EqualTo(184));
    }

    [Test]
    public void 성공_응답의_TOP5를_순서대로_읽는다()
    {
        // 실행: 실제 성공 응답을 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(SuccessJson);

        // 확인: 5개가 서버가 준 순서대로 담겨야 한다.
        Assert.That(result.top5_games, Has.Count.EqualTo(5));
        Assert.That(result.top5_games[0].rank, Is.EqualTo(1));
        Assert.That(result.top5_games[0].app_id, Is.EqualTo(578080));
        Assert.That(result.top5_games[0].name, Is.EqualTo("PUBG: BATTLEGROUNDS"));
        Assert.That(result.top5_games[0].playtime_hours, Is.EqualTo(241.1f).Within(HoursTolerance));
        Assert.That(result.top5_games[4].rank, Is.EqualTo(5));
        Assert.That(result.top5_games[4].name, Is.EqualTo("TEKKEN 7"));
        Assert.That(result.top5_games[4].playtime_hours, Is.EqualTo(89.8f).Within(HoursTolerance));
    }

    [Test]
    public void 플레이한_게임이_5개_미만이면_있는_만큼만_읽는다()
    {
        // 준비: 0시간 게임을 빼고 2개만 남은 응답을 만든다.
        string json =
            "{\"success\":true,\"nickname\":\"A\",\"total_games\":10,\"top5_games\":[" +
            "{\"rank\":1,\"app_id\":1,\"name\":\"G1\",\"playtime_hours\":2.0}," +
            "{\"rank\":2,\"app_id\":2,\"name\":\"G2\",\"playtime_hours\":0.5}]}";

        // 실행: 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(json);

        // 확인: 2개만 담기고, 보유 게임 수는 그대로여야 한다.
        Assert.That(result.top5_games, Has.Count.EqualTo(2));
        Assert.That(result.total_games, Is.EqualTo(10));
    }

    [Test]
    public void 플레이한_게임이_없으면_빈_목록이다()
    {
        // 준비: TOP 5가 빈 배열인 응답을 만든다.
        string json = "{\"success\":true,\"nickname\":\"A\",\"total_games\":3,\"top5_games\":[]}";

        // 실행: 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(json);

        // 확인: null이 아니라 빈 목록이어야 화면이 그대로 순회할 수 있다.
        Assert.That(result.top5_games, Is.Not.Null.And.Empty);
    }

    [Test]
    public void 한글_게임_이름을_그대로_읽는다()
    {
        // 준비: 서버는 한글을 이스케이프하지 않고 보낸다.
        string json =
            "{\"success\":true,\"top5_games\":[{\"rank\":1,\"app_id\":1,\"name\":\"로스트아크\",\"playtime_hours\":1.0}]}";

        // 실행: 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(json);

        // 확인: 이름이 깨지지 않아야 한다.
        Assert.That(result.top5_games[0].name, Is.EqualTo("로스트아크"));
    }

    [Test]
    public void 모르는_필드가_더_와도_아는_필드는_읽는다()
    {
        // 준비: 서버가 나중에 필드를 더 보내는 경우를 흉내 낸다.
        string json =
            "{\"success\":true,\"nickname\":\"Lime\",\"genre_summary\":{\"Action\":10},\"total_games\":1,\"top5_games\":[]}";

        // 실행: 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(json);

        // 확인: 아는 필드는 그대로 담겨야 한다.
        Assert.That(result.nickname, Is.EqualTo("Lime"));
        Assert.That(result.total_games, Is.EqualTo(1));
    }

    [Test]
    public void 오류_응답의_코드와_문구를_읽는다()
    {
        // 실행: 실제 404 응답을 읽는다.
        SteamErrorDTO result = JsonUtility.FromJson<SteamErrorDTO>(NotFoundJson);

        // 확인: 실패 표시, 오류 코드, 한글 문구가 담겨야 한다.
        Assert.That(result.success, Is.False);
        Assert.That(result.error_code, Is.EqualTo("USER_NOT_FOUND"));
        Assert.That(result.message, Is.EqualTo("Steam 유저를 찾을 수 없습니다."));
    }

    [Test]
    public void 오류_응답을_성공_DTO로_읽으면_success가_false이고_목록이_비어_있다()
    {
        // 실행: 오류 응답을 성공 DTO로 잘못 읽는다.
        SteamTop5DTO result = JsonUtility.FromJson<SteamTop5DTO>(NotFoundJson);

        // 확인: success로 오류임을 알 수 있고, 목록은 비어 있어야 한다.
        Assert.That(result.success, Is.False);
        Assert.That(result.nickname, Is.Null.Or.Empty);
        Assert.That(result.top5_games, Is.Null.Or.Empty);
    }
}
