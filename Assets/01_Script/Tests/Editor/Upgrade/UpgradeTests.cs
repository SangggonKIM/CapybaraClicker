using System;
using System.Reflection;
using NUnit.Framework;

// 업그레이드 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class UpgradeTests
{
    private const double BaseCost = 100d;
    private const double CostGrowthRate = 1.5d;
    private const double EffectPerLevel = 2d;
    private const int MaxLevel = 5;

    [Test]
    public void 레벨_0이면_비용은_기본_비용이다()
    {
        // 준비: 레벨 0의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 비용을 읽는다.
        Currency cost = upgrade.Cost;

        // 확인: 기본 비용이어야 한다.
        Assert.That(cost.Amount, Is.EqualTo(BaseCost));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨 0의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 레벨을 하나 올리고 비용을 읽는다.
        upgrade.TryLevelUp();
        Currency cost = upgrade.Cost;

        // 확인: 기본 비용에 비용 증가율이 한 번 곱해져야 한다.
        Assert.That(cost.Amount, Is.EqualTo(BaseCost * CostGrowthRate).Within(1e-9));
    }

    [Test]
    public void 레벨이_3이면_효과는_레벨당_효과의_3배다()
    {
        // 준비: 레벨 3의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 3);

        // 실행: 효과를 읽는다.
        double effect = upgrade.Effect;

        // 확인: 레벨당 효과 × 레벨이어야 한다.
        Assert.That(effect, Is.EqualTo(EffectPerLevel * 3));
    }

    [Test]
    public void 최대_레벨이면_레벨을_올릴_수_없다고_답한다()
    {
        // 준비: 최대 레벨의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        bool result = upgrade.TryLevelUp();

        // 확인: 올리지 못했다고 답해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 최대_레벨이면_레벨이_그대로다()
    {
        // 준비: 최대 레벨의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 그대로여야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 실행·확인: 음수 레벨로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), -1));
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 실행·확인: 최대 레벨보다 큰 레벨로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), MaxLevel + 1));
    }

    // 테스트용 기획 값을 만든다. UpgradeSpec은 Inspector 값만 있어 리플렉션으로 채운다.
    private static UpgradeSpec CreateSpec()
    {
        UpgradeSpec spec = new UpgradeSpec();
        SetField(spec, "_type", UpgradeType.ClickFlat);
        SetField(spec, "_name", "테스트 업그레이드");
        SetField(spec, "_descriptionFormat", "{0}");
        SetField(spec, "_costCurrencyType", CurrencyType.Gold);
        SetField(spec, "_baseCost", BaseCost);
        SetField(spec, "_costGrowthRate", CostGrowthRate);
        SetField(spec, "_effectPerLevel", EffectPerLevel);
        SetField(spec, "_maxLevel", MaxLevel);
        return spec;
    }

    private static void SetField(UpgradeSpec spec, string fieldName, object value)
    {
        // 비공개 필드를 이름으로 찾아 값을 넣는다.
        FieldInfo field = typeof(UpgradeSpec).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(spec, value);
    }
}
