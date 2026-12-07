using System;

// 기획 값 하나와 지금 레벨을 들고 있는 업그레이드 엔티티. 종류(Type)로 서로를 구별한다.
public class Upgrade : IReadOnlyUpgrade
{
    private readonly UpgradeSpec _spec;

    // 이 업그레이드의 종류
    public UpgradeType Type => _spec.Type;

    // 이 업그레이드의 기획 값
    public UpgradeSpec Spec => _spec;

    // 지금 레벨
    public int Level { get; private set; }

    // 최대 레벨인지 알려준다.
    public bool IsMaxLevel => Level >= _spec.MaxLevel;

    // 지금 레벨에서 다음 레벨로 올리는 데 드는 비용 (기본 비용 × 비용 증가율^레벨)
    public Currency Cost => new Currency(_spec.CostCurrencyType, _spec.BaseCost * Math.Pow(_spec.CostGrowthRate, Level));

    // 지금 레벨의 효과 (레벨당 효과 × 레벨)
    public double Effect => _spec.EffectPerLevel * Level;

    // 기획 값과 시작 레벨로 업그레이드를 만든다. 잘못된 값이면 어떤 값인지 적은 예외를 던진다.
    public Upgrade(UpgradeSpec spec, int level = 0)
    {
        // 1단계: 기획 값이 있는지 확인한다.
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "업그레이드 기획 값이 없습니다.");
        }

        // 2단계: 기획 값이 말이 되는지 확인한다. NaN도 걸러지도록 "맞는 조건"의 부정으로 검사한다.
        string label = $"{spec.Type}({spec.Name})";
        if (!(spec.BaseCost > 0d) || double.IsInfinity(spec.BaseCost))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.BaseCost, $"{label}의 기본 비용은 0보다 큰 유한한 값이어야 합니다.");
        }

        if (!(spec.CostGrowthRate > 1d) || double.IsInfinity(spec.CostGrowthRate))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.CostGrowthRate, $"{label}의 비용 증가율은 1보다 큰 유한한 값이어야 합니다.");
        }

        if (!(spec.EffectPerLevel > 0d) || double.IsInfinity(spec.EffectPerLevel))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.EffectPerLevel, $"{label}의 레벨당 효과는 0보다 큰 유한한 값이어야 합니다.");
        }

        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.MaxLevel, $"{label}의 최대 레벨은 0보다 커야 합니다.");
        }

        // 3단계: 레벨이 0부터 최대 레벨 사이인지 확인한다.
        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, $"{label}의 레벨은 0부터 최대 레벨({spec.MaxLevel})까지여야 합니다.");
        }

        _spec = spec;
        Level = level;
    }

    // 레벨을 하나 올린다. 최대 레벨이면 올리지 않고 false를 돌려준다.
    public bool TryLevelUp()
    {
        // 최대 레벨이면 올리지 않는다
        if (IsMaxLevel)
        {
            return false;
        }

        // 레벨을 하나 올린다
        Level++;
        return true;
    }
}
