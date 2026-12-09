using System;
using NUnit.Framework;

// 룰렛 기록이 남은 횟수를 계산하고, 새 날을 판단하고, 돌린 뒤의 새 값을 만들고, 잘못된 값을 거부하는지 확인하는 테스트.
public class RouletteRecordTests
{
    // 테스트의 오늘, 어제, 내일
    private static readonly DateTime Today = new DateTime(2026, 12, 9);
    private static readonly DateTime Yesterday = Today.AddDays(-1);
    private static readonly DateTime Tomorrow = Today.AddDays(1);

    [Test]
    public void 한_번도_돌린_적_없으면_남은_횟수는_3이다()
    {
        // 준비: 0회, 날짜 없음
        var record = new RouletteRecord(0, null);

        // 실행·확인: 3
        Assert.That(record.GetRemaining(Today), Is.EqualTo(3));
    }

    [Test]
    public void 한_번도_돌린_적_없을_때_돌리면_돌린_횟수_1_날짜_오늘이고_남은_횟수는_2다()
    {
        // 준비: 0회, 날짜 없음
        var record = new RouletteRecord(0, null);

        // 실행: 오늘 돌린다.
        RouletteRecord spun = record.Spin(Today);

        // 확인: 1회, 오늘, 남은 2
        Assert.That(spun.SpinCount, Is.EqualTo(1));
        Assert.That(spun.LastSpinDate, Is.EqualTo(Today));
        Assert.That(spun.GetRemaining(Today), Is.EqualTo(2));
    }

    [Test]
    public void 돌린_뒤에도_원래_기록은_바뀌지_않는다()
    {
        // 준비: 0회, 날짜 없음
        var record = new RouletteRecord(0, null);

        // 실행: 돌린다.
        record.Spin(Today);

        // 확인: 원래 값 그대로
        Assert.That(record.SpinCount, Is.EqualTo(0));
        Assert.That(record.LastSpinDate, Is.Null);
    }

    [Test]
    public void 오늘_2번_돌린_기록에서_돌리면_남은_횟수는_0이다()
    {
        // 준비: 오늘 2회
        var record = new RouletteRecord(2, Today);

        // 실행·확인: 남은 0
        Assert.That(record.Spin(Today).GetRemaining(Today), Is.EqualTo(0));
    }

    [Test]
    public void 오늘_3번_돌린_기록은_돌릴_수_없다()
    {
        // 준비: 오늘 3회
        var record = new RouletteRecord(3, Today);

        // 실행·확인: 거짓
        Assert.That(record.CanSpin(Today), Is.False);
    }

    [Test]
    public void 오늘_3번_돌린_기록에서_돌리면_예외가_나고_원래_기록은_그대로다()
    {
        // 준비: 오늘 3회
        var record = new RouletteRecord(3, Today);

        // 실행: 돌린다.
        Assert.Throws<InvalidOperationException>(() => record.Spin(Today));

        // 확인: 원래 값 그대로
        Assert.That(record.SpinCount, Is.EqualTo(3));
        Assert.That(record.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 마지막_날짜가_오늘이고_1번_돌렸으면_초기화하지_않고_남은_횟수는_2다()
    {
        // 준비: 오늘 1회
        var record = new RouletteRecord(1, Today);

        // 실행·확인: 2
        Assert.That(record.GetRemaining(Today), Is.EqualTo(2));
    }

    [Test]
    public void 마지막_날짜가_어제이고_3번_돌렸으면_남은_횟수는_3이다()
    {
        // 준비: 어제 3회
        var record = new RouletteRecord(3, Yesterday);

        // 실행·확인: 새 날이라 3
        Assert.That(record.GetRemaining(Today), Is.EqualTo(3));
    }

    [Test]
    public void 마지막_날짜가_어제이고_1번만_돌렸어도_오늘_남은_횟수는_3이다()
    {
        // 준비: 어제 1회
        var record = new RouletteRecord(1, Yesterday);

        // 실행·확인: 이월 없이 3
        Assert.That(record.GetRemaining(Today), Is.EqualTo(3));
    }

    [Test]
    public void 마지막_날짜가_어제이고_3번_돌린_기록에서_오늘_돌리면_돌린_횟수_1_날짜_오늘이다()
    {
        // 준비: 어제 3회
        var record = new RouletteRecord(3, Yesterday);

        // 실행: 오늘 돌린다.
        RouletteRecord spun = record.Spin(Today);

        // 확인: 1회, 오늘
        Assert.That(spun.SpinCount, Is.EqualTo(1));
        Assert.That(spun.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 마지막_날짜가_내일이고_3번_돌렸으면_시계를_뒤로_돌려도_남은_횟수는_0이다()
    {
        // 준비: 내일 3회 (시계를 뒤로 돌린 상황)
        var record = new RouletteRecord(3, Tomorrow);

        // 실행·확인: 초기화하지 않고 0
        Assert.That(record.GetRemaining(Today), Is.EqualTo(0));
    }

    [Test]
    public void 마지막_날짜가_내일인데_오늘_돌리면_마지막_날짜는_내일로_남는다()
    {
        // 준비: 내일 1회 (시계를 뒤로 돌린 상황)
        var record = new RouletteRecord(1, Tomorrow);

        // 실행: 오늘 돌린다.
        RouletteRecord spun = record.Spin(Today);

        // 확인: 횟수는 이어지고 날짜는 뒤로 가지 않는다.
        Assert.That(spun.SpinCount, Is.EqualTo(2));
        Assert.That(spun.LastSpinDate, Is.EqualTo(Tomorrow));
    }

    [Test]
    public void 어제_23시_59분에_3번_돌렸으면_오늘_0시에는_남은_횟수가_3이다()
    {
        // 준비: 어제 23:59에 3회
        var record = new RouletteRecord(3, Yesterday.AddHours(23).AddMinutes(59));

        // 실행·확인: 오늘 00:00은 새 날
        Assert.That(record.GetRemaining(Today), Is.EqualTo(3));
    }

    [Test]
    public void 같은_날_0시에_돌리고_23시_59분이면_새_날이_아니다()
    {
        // 준비: 오늘 00:00에 3회
        var record = new RouletteRecord(3, Today);

        // 실행·확인: 오늘 23:59도 같은 날이라 0
        Assert.That(record.GetRemaining(Today.AddHours(23).AddMinutes(59)), Is.EqualTo(0));
    }

    [TestCase(-1)]
    [TestCase(4)]
    public void 돌린_횟수가_범위_밖이면_만들_수_없다(int spinCount)
    {
        // 실행·확인: 0~3 밖은 예외
        Assert.Throws<ArgumentOutOfRangeException>(() => new RouletteRecord(spinCount, Today));
    }

    [Test]
    public void 돌린_횟수가_0인데_날짜가_있으면_만들_수_없다()
    {
        // 실행·확인: 짝이 맞지 않으면 예외
        Assert.Throws<ArgumentException>(() => new RouletteRecord(0, Today));
    }

    [Test]
    public void 돌린_횟수가_1_이상인데_날짜가_없으면_만들_수_없다()
    {
        // 실행·확인: 짝이 맞지 않으면 예외
        Assert.Throws<ArgumentException>(() => new RouletteRecord(2, null));
    }
}
