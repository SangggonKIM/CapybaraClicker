using System;
using NUnit.Framework;

// 재화 종류의 하드 커런시 판단(젬만 하드 커런시, 정하지 않은 종류는 예외)을 확인하는 테스트.
public class CurrencyTypeExtensionTests
{
    [Test]
    public void 젬은_하드_커런시다()
    {
        // 실행·확인: 젬은 바로 저장해야 하는 재화여야 한다.
        Assert.That(CurrencyType.Gem.IsHardCurrency(), Is.True);
    }

    [Test]
    public void 골드는_하드_커런시가_아니다()
    {
        // 실행·확인: 골드는 자동 저장을 기다리는 재화여야 한다.
        Assert.That(CurrencyType.Gold.IsHardCurrency(), Is.False);
    }

    [Test]
    public void 모든_재화_종류가_하드_커런시인지_정해져_있다()
    {
        // 실행·확인: Count 앞의 모든 종류가 예외 없이 판단되어야 한다(새 종류를 추가하고 정하지 않으면 실패한다).
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            CurrencyType type = (CurrencyType)i;
            Assert.DoesNotThrow(() => type.IsHardCurrency(), $"{type}의 하드 커런시 여부가 정해지지 않았습니다.");
        }
    }

    [TestCase(CurrencyType.Count)]
    [TestCase((CurrencyType)99)]
    public void 정의되지_않은_종류는_예외다(CurrencyType type)
    {
        // 실행·확인: 개수를 뜻하는 Count나 없는 값은 예외여야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => type.IsHardCurrency());
    }
}
