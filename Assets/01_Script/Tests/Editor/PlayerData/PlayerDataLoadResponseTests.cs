using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// 서버의 플레이어 데이터 응답을 불러오기 결과(성공·실패와 응답 코드)로 바꾸는 규칙을 확인하는 테스트.
public class PlayerDataLoadResponseTests
{
    [Test]
    public void 성공_응답이면_데이터를_읽는다()
    {
        // 준비: 골드 100, 클릭 업그레이드 레벨 3이 담긴 응답을 만든다.
        ServerResponse response = new ServerResponse(200, "{\"currencies\":{\"Gold\":100},\"upgrades\":{\"ClickFlat\":3}}");

        // 실행: 응답을 결과로 바꾼다.
        PlayerDataLoadResult result = PlayerDataRepository.ParseLoadResponse(response);

        // 확인: 성공이고 값이 그대로 들어 있어야 한다.
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.StatusCode, Is.EqualTo(200));
        Assert.That(result.Data.currencies[CurrencyType.Gold], Is.EqualTo(100d));
        Assert.That(result.Data.upgrades[UpgradeType.ClickFlat], Is.EqualTo(3d));
    }

    [Test]
    public void 빠진_항목은_빈_목록으로_채운다()
    {
        // 준비: 재화만 있고 업그레이드가 빠진 응답을 만든다.
        ServerResponse response = new ServerResponse(200, "{\"currencies\":{\"Gem\":5}}");

        // 실행: 응답을 결과로 바꾼다.
        PlayerDataLoadResult result = PlayerDataRepository.ParseLoadResponse(response);

        // 확인: 성공이고 업그레이드는 null이 아닌 빈 목록이어야 한다.
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Data.upgrades, Is.Not.Null);
        Assert.That(result.Data.upgrades, Is.Empty);
    }

    [TestCase(0)]
    [TestCase(401)]
    [TestCase(404)]
    [TestCase(500)]
    [TestCase(503)]
    public void 실패_응답이면_그_응답_코드로_실패한다(long statusCode)
    {
        // 준비: 실패 코드의 응답을 만든다.
        ServerResponse response = new ServerResponse(statusCode, string.Empty);

        // 실행: 응답을 결과로 바꾼다.
        PlayerDataLoadResult result = PlayerDataRepository.ParseLoadResponse(response);

        // 확인: 실패이고 응답 코드가 남아 있어야 하며 데이터는 없어야 한다.
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.StatusCode, Is.EqualTo(statusCode));
        Assert.That(result.Data, Is.Null);
    }

    [Test]
    public void 성공_코드여도_깨진_JSON이면_에러를_남기고_실패한다()
    {
        // 준비: 200이지만 본문이 깨진 JSON인 응답을 만들고, 읽기 실패 에러 로그가 남을 것을 알린다.
        ServerResponse response = new ServerResponse(200, "{깨진 json");
        LogAssert.Expect(LogType.Error, new Regex("플레이어 데이터를 읽을 수 없습니다"));

        // 실행: 응답을 결과로 바꾼다.
        PlayerDataLoadResult result = PlayerDataRepository.ParseLoadResponse(response);

        // 확인: 실패여야 한다.
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Data, Is.Null);
    }

    [TestCase("")]
    [TestCase("null")]
    public void 성공_코드여도_본문을_읽을_수_없으면_실패한다(string body)
    {
        // 준비: 200이지만 본문이 잘못된 응답을 만든다.
        ServerResponse response = new ServerResponse(200, body);

        // 실행: 응답을 결과로 바꾼다.
        PlayerDataLoadResult result = PlayerDataRepository.ParseLoadResponse(response);

        // 확인: 실패여야 한다.
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Data, Is.Null);
    }

    [Test]
    public void 응답이_없으면_연결_실패로_본다()
    {
        // 실행: null 응답을 결과로 바꾼다.
        PlayerDataLoadResult result = PlayerDataRepository.ParseLoadResponse(null);

        // 확인: 응답 코드 0의 실패여야 한다.
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.StatusCode, Is.EqualTo(0));
    }

    [Test]
    public void 불러오기_전에는_불러온_상태가_아니다()
    {
        // 실행·확인: 새로 만든 저장소는 아직 불러오지 않은 상태여야 한다(이때 저장은 서버로 보내지 않는다).
        Assert.That(new PlayerDataRepository("test-token").IsLoaded, Is.False);
    }
}
