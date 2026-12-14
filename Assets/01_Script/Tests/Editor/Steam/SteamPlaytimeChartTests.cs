using System.Collections.Generic;
using NUnit.Framework;

// 플레이 시간 막대 길이 규칙(가장 긴 시간이 1, 최소 길이, 잘못된 값은 0)을 확인하는 테스트.
public class SteamPlaytimeChartTests
{
    private const float Tolerance = 0.0001f;

    [Test]
    public void 가장_긴_시간을_찾는다()
    {
        // 준비: 순서가 섞인 목록을 만든다.
        List<SteamGameDTO> games = new List<SteamGameDTO> { Game(89.8f), Game(241.1f), Game(178.2f) };

        // 실행·확인: 241.1이어야 한다.
        Assert.That(SteamPlaytimeChart.GetMaxHours(games), Is.EqualTo(241.1f).Within(Tolerance));
    }

    [Test]
    public void 목록이_비거나_null이면_가장_긴_시간은_0이다()
    {
        // 실행·확인: 둘 다 0이어야 한다.
        Assert.That(SteamPlaytimeChart.GetMaxHours(new List<SteamGameDTO>()), Is.EqualTo(0f));
        Assert.That(SteamPlaytimeChart.GetMaxHours(null), Is.EqualTo(0f));
    }

    [Test]
    public void 가장_긴_시간은_막대_길이_1이다()
    {
        // 실행·확인: 1위는 꽉 찬 막대여야 한다.
        Assert.That(SteamPlaytimeChart.GetRatio(241.1f, 241.1f), Is.EqualTo(1f).Within(Tolerance));
    }

    [Test]
    public void 절반_시간은_막대_길이_0_5다()
    {
        // 실행·확인: 비율 그대로여야 한다.
        Assert.That(SteamPlaytimeChart.GetRatio(50f, 100f), Is.EqualTo(0.5f).Within(Tolerance));
    }

    [Test]
    public void 아주_짧은_시간도_최소_길이로_보인다()
    {
        // 실행: 0.1시간 대 241.1시간의 비율을 구한다.
        float ratio = SteamPlaytimeChart.GetRatio(0.1f, 241.1f);

        // 확인: 0이 아니라 최소 길이여야 한다.
        Assert.That(ratio, Is.EqualTo(SteamPlaytimeChart.MinVisibleRatio).Within(Tolerance));
    }

    [Test]
    public void 기준보다_길어도_1을_넘지_않는다()
    {
        // 실행·확인: 1로 잘려야 한다.
        Assert.That(SteamPlaytimeChart.GetRatio(300f, 100f), Is.EqualTo(1f).Within(Tolerance));
    }

    [TestCase(0f, 100f)]
    [TestCase(-1f, 100f)]
    [TestCase(50f, 0f)]
    [TestCase(float.NaN, 100f)]
    [TestCase(50f, float.NaN)]
    public void 시간이나_기준이_잘못되면_막대_길이는_0이다(float hours, float maxHours)
    {
        // 실행·확인: 0이어야 한다.
        Assert.That(SteamPlaytimeChart.GetRatio(hours, maxHours), Is.EqualTo(0f));
    }

    private static SteamGameDTO Game(float hours)
    {
        return new SteamGameDTO { rank = 1, app_id = 1, name = "G", playtime_hours = hours };
    }
}
