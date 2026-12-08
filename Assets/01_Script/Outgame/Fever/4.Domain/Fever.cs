using System;

// 기획 값을 검증하고 피버 게이지를 올리는 엔티티
public class Fever : IReadOnlyFever
{
    // 피버 중 대미지 배율 (spec-fixed 1.2)
    private const double FeverDamageMultiplier = 2d;

    private readonly FeverSpec _spec;

    // 피버가 아닐 때 누른 플레이어 클릭 수
    public int GaugeCount { get; private set; }

    // 게이지 퍼센트 (정수 나눗셈, 내림)
    public int GaugePercent => GaugeCount * 100 / _spec.RequiredClicks;

    // 게이지 비율
    public float GaugeRatio => (float)GaugeCount / _spec.RequiredClicks;

    // 피버 중인지
    public bool IsFever { get; private set; }

    // 피버 중이면 FeverDamageMultiplier, 아니면 1
    public double DamageMultiplier => IsFever ? FeverDamageMultiplier : 1d;

    // 피버 중이면 남은 게임 시간(초), 아니면 0
    public float RemainingTime { get; private set; }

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

    // 피버가 아니면 게이지를 1 올리고, 필요 클릭 수에 닿으면 피버를 시작하고 true를 돌려준다
    public bool TryAddClick()
    {
        // 피버 중에는 게이지를 바꾸지 않는다
        if (IsFever)
        {
            return false;
        }

        // 게이지를 하나 올린다
        GaugeCount++;

        // 필요 클릭 수에 닿지 않았으면 피버를 시작하지 않는다
        if (GaugeCount < _spec.RequiredClicks)
        {
            return false;
        }

        // 필요 클릭 수에 닿았으면 피버를 시작한다
        IsFever = true;
        RemainingTime = _spec.Duration;
        return true;
    }

    // 피버 중일 때만 RemainingTime을 deltaTime만큼 줄인다
    // 0 이하가 되면 피버를 끝내고 GaugeCount와 RemainingTime을 0으로 하고 true를 돌려준다 (넘친 시간은 버린다)
    // 피버가 아니면 아무것도 바꾸지 않고 false
    public bool Tick(float deltaTime)
    {
        // 피버가 아니면 아무것도 바꾸지 않는다
        if (!IsFever)
        {
            return false;
        }

        // 남은 시간을 줄인다
        RemainingTime -= deltaTime;

        // 아직 남았으면 계속한다
        if (RemainingTime > 0f)
        {
            return false;
        }

        // 시간이 다 됐으면 피버를 끝내고 게이지와 남은 시간을 비운다 (넘친 시간은 버린다)
        IsFever = false;
        GaugeCount = 0;
        RemainingTime = 0f;
        return true;
    }
}
