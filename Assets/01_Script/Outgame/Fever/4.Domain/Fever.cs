using System;

// 기획 값을 검증하고 피버 게이지를 올리는 엔티티
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;

    // 피버가 아닐 때 누른 플레이어 클릭 수
    public int GaugeCount { get; private set; }

    // 게이지 퍼센트 (정수 나눗셈, 내림)
    public int GaugePercent => GaugeCount * 100 / _spec.RequiredClicks;

    // 게이지 비율
    public float GaugeRatio => (float)GaugeCount / _spec.RequiredClicks;

    // 피버 중인지
    public bool IsFever { get; private set; }

    // 기획 값을 검사하고 게이지 0, 피버 아님으로 시작한다
    public Fever(FeverSpec spec)
    {
        // 1단계: 기획 값이 있는지 확인한다
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "피버 기획 값이 없습니다.");
        }

        // 2단계: 필요 클릭 수가 0보다 큰지 확인한다
        if (spec.RequiredClicks <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.RequiredClicks, "피버의 필요 클릭 수는 0보다 커야 합니다.");
        }

        // 3단계: 피버 시간이 0보다 큰지 확인한다. NaN도 걸러지도록 "맞는 조건"의 부정으로 검사한다
        if (!(spec.Duration > 0f))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.Duration, "피버 시간은 0보다 커야 합니다.");
        }

        // 4단계: 기획 값을 들고 게이지 0, 피버 아님으로 시작한다
        _spec = spec;
        GaugeCount = 0;
        IsFever = false;
    }

    // 게이지를 1 올린다. 이슈 1에서는 피버를 시작하지 않으므로 늘 false를 돌려준다(시작은 이슈 2)
    public bool TryAddClick()
    {
        // 게이지가 필요 클릭 수에 닿았으면 더 세지 않는다
        if (GaugeCount < _spec.RequiredClicks)
        {
            // 게이지를 하나 올린다
            GaugeCount++;
        }

        // 피버 시작은 이슈 2에서 정하므로 늘 false다
        return false;
    }
}
