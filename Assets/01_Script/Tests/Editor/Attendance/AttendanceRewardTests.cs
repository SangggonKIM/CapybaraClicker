using System;
using System.Reflection;
using NUnit.Framework;

// 출석 보상 한 칸이 Currency로 바뀔 때 정해 둔 규칙을 지키는지 확인하는 테스트.
public class AttendanceRewardTests
{
    [Test]
    public void 종류가_Gold_금액이_100이면_CurrencyType_Gold_100을_돌려준다()
    {
        // 준비: 골드 100 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gold, 100d);

        // 실행: Currency로 바꾼다.
        Currency currency = reward.ToCurrency();

        // 확인: 골드 100이어야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gold, 100d)));
    }

    [Test]
    public void 종류가_Gem_금액이_5이면_CurrencyType_Gem_5를_돌려준다()
    {
        // 준비: 젬 5 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 5d);

        // 실행: Currency로 바꾼다.
        Currency currency = reward.ToCurrency();

        // 확인: 젬 5여야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, 5d)));
    }

    [Test]
    public void 금액이_0이면_예외_없이_금액_0인_Currency를_돌려준다()
    {
        // 준비: 골드 0 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gold, 0d);

        // 실행: Currency로 바꾼다.
        Currency currency = reward.ToCurrency();

        // 확인: 금액이 0이어야 한다.
        Assert.That(currency.Amount, Is.EqualTo(0d));
    }

    [Test]
    public void 금액이_음수_1이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 금액이 -1인 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gold, -1d);

        // 실행·확인: Currency로 바꾸면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 금액이_NaN이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 금액이 NaN인 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gold, double.NaN);

        // 실행·확인: Currency로 바꾸면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 금액이_PositiveInfinity이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 금액이 양의 무한대인 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Gold, double.PositiveInfinity);

        // 실행·확인: Currency로 바꾸면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 종류가_CurrencyType_Count이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 종류가 Count인 보상을 만든다.
        AttendanceReward reward = CreateReward(CurrencyType.Count, 100d);

        // 실행·확인: Currency로 바꾸면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    // 테스트용 보상을 만든다. AttendanceReward는 Inspector 값만 있어 리플렉션으로 채운다.
    private static AttendanceReward CreateReward(CurrencyType type, double amount)
    {
        AttendanceReward reward = new AttendanceReward();
        SetField(reward, "_currencyType", type);
        SetField(reward, "_amount", amount);
        return reward;
    }

    private static void SetField(AttendanceReward reward, string fieldName, object value)
    {
        // 비공개 필드를 이름으로 찾아 값을 넣는다.
        FieldInfo field = typeof(AttendanceReward).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(reward, value);
    }
}
