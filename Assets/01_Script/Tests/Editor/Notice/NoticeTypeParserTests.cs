using NUnit.Framework;

// 서버 공지 종류 문자열을 NoticeType으로 바꾸는 규칙(정확한 이름만 인정, 그 밖에는 Notice)을 확인하는 테스트.
public class NoticeTypeParserTests
{
    [TestCase("Notice", NoticeType.Notice)]
    [TestCase("Event", NoticeType.Event)]
    [TestCase("Update", NoticeType.Update)]
    public void 서버_종류_이름은_그_종류가_된다(string value, NoticeType expected)
    {
        // 실행·확인: 서버 type 컬럼 값은 같은 이름의 종류여야 한다.
        Assert.That(NoticeTypeParser.Parse(value), Is.EqualTo(expected));
    }

    [Test]
    public void 앞뒤_공백은_무시한다()
    {
        // 실행·확인: 공백이 붙어 있어도 같은 종류여야 한다.
        Assert.That(NoticeTypeParser.Parse("  Event "), Is.EqualTo(NoticeType.Event));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void 비어_있으면_공지다(string value)
    {
        // 실행·확인: 종류가 없으면 기본 종류인 공지여야 한다.
        Assert.That(NoticeTypeParser.Parse(value), Is.EqualTo(NoticeType.Notice));
    }

    [TestCase("Maintenance")]
    [TestCase("event")]
    [TestCase("1")]
    public void 모르는_값이면_공지다(string value)
    {
        // 실행·확인: 정해지지 않은 이름, 대소문자가 다른 이름, 숫자는 공지를 숨기지 않도록 공지여야 한다.
        Assert.That(NoticeTypeParser.Parse(value), Is.EqualTo(NoticeType.Notice));
    }
}
