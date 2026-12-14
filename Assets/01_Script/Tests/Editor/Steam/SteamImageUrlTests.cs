using System;
using NUnit.Framework;

// app_id로 Steam CDN 이미지 주소를 만드는 규칙을 확인하는 테스트.
public class SteamImageUrlTests
{
    [Test]
    public void app_id로_머리_이미지_주소를_만든다()
    {
        // 실행·확인: PUBG(578080)의 주소가 CDN 형식과 같아야 한다.
        Assert.That(
            SteamImageUrl.GetHeaderUrl(578080),
            Is.EqualTo("https://cdn.cloudflare.steamstatic.com/steam/apps/578080/header.jpg"));
    }

    [Test]
    public void 큰_app_id도_자릿수_구분_없이_만든다()
    {
        // 실행·확인: 7자리 app_id에 쉼표 같은 구분 기호가 들어가지 않아야 한다.
        Assert.That(SteamImageUrl.GetHeaderUrl(3419430), Does.Contain("/apps/3419430/"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void app_id가_1보다_작으면_예외가_난다(int appId)
    {
        // 실행·확인: 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => SteamImageUrl.GetHeaderUrl(appId));
    }
}
