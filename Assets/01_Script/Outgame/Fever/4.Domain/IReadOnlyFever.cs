// 피버 상태를 읽기만 하는 약속
public interface IReadOnlyFever
{
    // 피버가 아닐 때 누른 플레이어 클릭 수
    int GaugeCount { get; }

    // GaugeCount * 100 / RequiredClicks (정수 나눗셈, 내림)
    int GaugePercent { get; }

    // GaugeCount / RequiredClicks
    float GaugeRatio { get; }

    // 피버 중인지
    bool IsFever { get; }

    // 피버 중이면 2, 아니면 1
    double DamageMultiplier { get; }

    // 피버 중이면 남은 게임 시간(초), 아니면 0
    float RemainingTime { get; }
}
