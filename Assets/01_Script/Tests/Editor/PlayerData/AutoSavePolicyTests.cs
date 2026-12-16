using System;
using NUnit.Framework;

// 자동 저장 규칙(마지막 변경 3초 후 저장, 계속 바뀌어도 첫 변경 10초 후 저장)을 확인하는 테스트.
public class AutoSavePolicyTests
{
    private AutoSavePolicy _policy;

    [SetUp]
    public void SetUp()
    {
        // 준비: 매 테스트마다 새 규칙을 만든다.
        _policy = new AutoSavePolicy();
    }

    [Test]
    public void 처음에는_저장할_변경이_없다()
    {
        // 실행·확인: 바뀐 것이 없으면 더티가 아니고 저장하지 않아야 한다.
        Assert.That(_policy.IsDirty, Is.False);
        Assert.That(_policy.ShouldSave(100f), Is.False);
    }

    [Test]
    public void 변경되면_더티가_된다()
    {
        // 실행: 10초에 바뀐다.
        _policy.NotifyChanged(10f);

        // 확인: 더티여야 한다.
        Assert.That(_policy.IsDirty, Is.True);
    }

    [Test]
    public void 마지막_변경_후_3초가_지나기_전에는_저장하지_않는다()
    {
        // 준비: 10초에 바뀐다.
        _policy.NotifyChanged(10f);

        // 실행·확인: 2.9초 뒤에는 저장하지 않아야 한다.
        Assert.That(_policy.ShouldSave(12.9f), Is.False);
    }

    [Test]
    public void 마지막_변경_후_3초가_지나면_저장한다()
    {
        // 준비: 10초에 바뀐다.
        _policy.NotifyChanged(10f);

        // 실행·확인: 정확히 3초 뒤부터 저장해야 한다.
        Assert.That(_policy.ShouldSave(10f + AutoSavePolicy.DebounceSeconds), Is.True);
    }

    [Test]
    public void 다시_바뀌면_3초를_처음부터_다시_센다()
    {
        // 준비: 10초와 12초에 바뀐다.
        _policy.NotifyChanged(10f);
        _policy.NotifyChanged(12f);

        // 실행·확인: 첫 변경 기준 3초(13초)에는 저장하지 않고, 마지막 변경 기준 3초(15초)에 저장해야 한다.
        Assert.That(_policy.ShouldSave(13f), Is.False);
        Assert.That(_policy.ShouldSave(15f), Is.True);
    }

    [Test]
    public void 계속_바뀌어도_첫_변경_후_10초가_지나면_저장한다()
    {
        // 준비: 0초부터 0.5초마다 9.5초까지 계속 바뀐다(조용한 3초가 한 번도 없다).
        for (float t = 0f; t <= 9.5f; t += 0.5f)
        {
            _policy.NotifyChanged(t);
        }

        // 실행·확인: 9.9초에는 아직 저장하지 않고, 10초에는 저장해야 한다.
        Assert.That(_policy.ShouldSave(9.9f), Is.False);
        Assert.That(_policy.ShouldSave(AutoSavePolicy.MaxWaitSeconds), Is.True);
    }

    [Test]
    public void 저장하면_더티가_풀리고_저장하지_않는다()
    {
        // 준비: 10초에 바뀐 뒤 저장한다.
        _policy.NotifyChanged(10f);
        _policy.MarkSaved();

        // 실행·확인: 더티가 아니고 한참 뒤에도 저장하지 않아야 한다.
        Assert.That(_policy.IsDirty, Is.False);
        Assert.That(_policy.ShouldSave(100f), Is.False);
    }

    [Test]
    public void 저장_후_다시_바뀌면_최대_대기_시간을_새로_센다()
    {
        // 준비: 0초에 바뀌고 저장한 뒤, 20초부터 0.5초마다 계속 바뀐다.
        _policy.NotifyChanged(0f);
        _policy.MarkSaved();
        for (float t = 20f; t <= 29.5f; t += 0.5f)
        {
            _policy.NotifyChanged(t);
        }

        // 실행·확인: 예전 첫 변경(0초)이 아니라 새 첫 변경(20초) 기준으로 10초 뒤인 30초에 저장해야 한다.
        Assert.That(_policy.ShouldSave(29.9f), Is.False);
        Assert.That(_policy.ShouldSave(30f), Is.True);
    }

    [TestCase(float.NaN)]
    [TestCase(float.PositiveInfinity)]
    [TestCase(float.NegativeInfinity)]
    public void 잘못된_시각은_예외다(float now)
    {
        // 실행·확인: 기록과 판단 모두 예외여야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => _policy.NotifyChanged(now));
        Assert.Throws<ArgumentOutOfRangeException>(() => _policy.ShouldSave(now));
    }
}
