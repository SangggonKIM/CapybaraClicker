using System;
using NUnit.Framework;

// 재화 값 객체가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class CurrencyTests
{
    [Test]
    public void 음수_금액이면_만들_수_없다()
    {
        // 실행·확인: 음수 금액으로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Currency(CurrencyType.Gold, -1d));
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_합쳐진다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100d);
        Currency right = new Currency(CurrencyType.Gold, 50d);

        // 실행: 더한다.
        Currency result = left + right;

        // 확인: 금액이 합쳐져야 한다.
        Assert.That(result.Amount, Is.EqualTo(150d));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_줄어든다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100d);
        Currency right = new Currency(CurrencyType.Gold, 30d);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 금액이 줄어들어야 한다.
        Assert.That(result.Amount, Is.EqualTo(70d));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 준비: 작은 재화에서 큰 재화를 뺄 준비를 한다.
        Currency left = new Currency(CurrencyType.Gold, 30d);
        Currency right = new Currency(CurrencyType.Gold, 100d);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 0에서 멈춰야 한다.
        Assert.That(result.Amount, Is.EqualTo(0d));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 준비: 종류가 다른 재화 둘을 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 100d);
        Currency gem = new Currency(CurrencyType.Gem, 100d);

        // 실행·확인: 더하면 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() => { Currency unused = gold + gem; });
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 준비: 종류와 금액이 같은 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100d);
        Currency right = new Currency(CurrencyType.Gold, 100d);

        // 실행·확인: 같은 값이어야 한다.
        Assert.That(left == right, Is.True);
    }

    [Test]
    public void 금액이_다르면_다른_값이다()
    {
        // 준비: 종류는 같고 금액이 다른 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100d);
        Currency right = new Currency(CurrencyType.Gold, 101d);

        // 실행·확인: 다른 값이어야 한다.
        Assert.That(left == right, Is.False);
    }

    [Test]
    public void 종류가_다르면_금액이_같아도_다른_값이다()
    {
        // 준비: 금액은 같고 종류가 다른 재화 둘을 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 100d);
        Currency gem = new Currency(CurrencyType.Gem, 100d);

        // 실행·확인: 예외 없이 다른 값이어야 한다.
        Assert.That(gold == gem, Is.False);
    }
}
