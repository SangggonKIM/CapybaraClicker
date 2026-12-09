using NUnit.Framework;

// 룰렛 칸이 넣은 값을 그대로 돌려주고 Currency로 바뀌는지 확인하는 테스트.
public class RouletteSlotTests
{
    [Test]
    public void 보상_타입_젬_갯수_10인_칸을_Currency로_바꾸면_젬_10이다()
    {
        // 준비: 젬 10, 가중치 8
        var slot = new RouletteSlot(CurrencyType.Gem, 10, 8);

        // 실행·확인: 젬 10
        Assert.That(slot.ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 보상_타입_골드_갯수_50인_칸을_Currency로_바꾸면_골드_50이다()
    {
        // 준비: 골드 50
        var slot = new RouletteSlot(CurrencyType.Gold, 50, 1);

        // 실행·확인: 골드 50
        Assert.That(slot.ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 50)));
    }

    [Test]
    public void 만든_값을_그대로_돌려준다()
    {
        // 준비: 젬 30, 가중치 2
        var slot = new RouletteSlot(CurrencyType.Gem, 30, 2);

        // 확인: 넣은 값 그대로
        Assert.That(slot.CurrencyType, Is.EqualTo(CurrencyType.Gem));
        Assert.That(slot.Amount, Is.EqualTo(30));
        Assert.That(slot.Weight, Is.EqualTo(2));
    }
}
