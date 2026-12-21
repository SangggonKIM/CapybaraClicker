using System;
using NUnit.Framework;

// 공지 값 객체가 올바른 값만 만들어지는지(정의된 종류, 비지 않은 제목, 내용 기본값) 확인하는 테스트.
public class NoticeTests
{
    [Test]
    public void 만든_값을_그대로_가진다()
    {
        // 실행: 모든 값을 넣어 공지를 만든다.
        Notice notice = new Notice(7, NoticeType.Update, "1.2 업데이트", "새 업그레이드가 추가되었습니다.");

        // 확인: 넣은 값이 그대로 있어야 한다.
        Assert.That(notice.Id, Is.EqualTo(7));
        Assert.That(notice.Type, Is.EqualTo(NoticeType.Update));
        Assert.That(notice.Title, Is.EqualTo("1.2 업데이트"));
        Assert.That(notice.Description, Is.EqualTo("새 업그레이드가 추가되었습니다."));
    }

    [Test]
    public void 내용이_없으면_빈_문자열이다()
    {
        // 실행·확인: 내용이 null이면 빈 문자열이어야 한다.
        Assert.That(new Notice(1, NoticeType.Notice, "점검 안내", null).Description, Is.EqualTo(string.Empty));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void 제목이_비어_있으면_예외다(string title)
    {
        // 실행·확인: 목록에 보여 줄 제목이 없으면 만들 수 없어야 한다.
        Assert.Throws<ArgumentException>(() => new Notice(1, NoticeType.Notice, title, "내용"));
    }

    [Test]
    public void 정의되지_않은_종류는_예외다()
    {
        // 실행·확인: 없는 종류 값은 만들 수 없어야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Notice(1, (NoticeType)99, "제목", "내용"));
    }
}
