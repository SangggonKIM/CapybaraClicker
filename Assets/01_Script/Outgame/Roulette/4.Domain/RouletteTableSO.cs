using System;
using System.Collections.Generic;
using UnityEngine;

// 룰렛 6칸의 보상·가중치와 회전 시간을 들고, 값을 검사하고, 랜덤 값으로 당첨 칸을 고르는 ScriptableObject
[CreateAssetMenu(fileName = "RouletteTable", menuName = "CapybaraClicker/Roulette Table")]
public class RouletteTableSO : ScriptableObject
{
    // 휠의 칸 수
    public const int SlotCount = 6;

    [SerializeField] private List<RouletteSlot> _slots = new List<RouletteSlot>();

    [Tooltip("휠이 돌다 멈추기까지 걸리는 시간(초)")]
    [SerializeField] private float _spinDuration = 3f;

    // 칸 목록 (읽기 전용)
    public IReadOnlyList<RouletteSlot> Slots => _slots;

    // 휠 회전 시간(초)
    public float SpinDuration => _spinDuration;

    // 모든 칸 가중치의 합
    public int TotalWeight
    {
        get
        {
            // 칸이 없으면 0, 있으면 가중치를 모두 더한다
            int total = 0;
            if (_slots == null)
            {
                return total;
            }

            foreach (RouletteSlot slot in _slots)
            {
                total += slot == null ? 0 : slot.Weight;
            }

            return total;
        }
    }

    // 칸 표가 조건(정확히 6칸, 갯수 1 이상, 가중치 0 이상, 가중치 합 1 이상)을 지키는지 검사해 어긴 내용을 돌려준다. 비어 있으면 올바른 표다.
    public IReadOnlyList<string> Validate()
    {
        List<string> errors = new List<string>();

        // 1단계: 칸 수가 정확히 6개인지 확인한다
        int count = _slots == null ? 0 : _slots.Count;
        if (count != SlotCount)
        {
            errors.Add($"룰렛 칸은 {SlotCount}개여야 합니다. 지금 {count}개입니다.");
        }

        // 2단계: 칸마다 갯수와 가중치를 확인한다
        for (int i = 0; i < count; i++)
        {
            RouletteSlot slot = _slots[i];
            if (slot == null)
            {
                errors.Add($"룰렛 칸 {i}이 비어 있습니다.");
                continue;
            }

            if (slot.Amount < 1)
            {
                errors.Add($"룰렛 칸 {i}의 보상 갯수는 1 이상이어야 합니다. 지금 {slot.Amount}입니다.");
            }

            if (slot.Weight < 0)
            {
                errors.Add($"룰렛 칸 {i}의 가중치는 0 이상이어야 합니다. 지금 {slot.Weight}입니다.");
            }
        }

        // 3단계: 뽑을 칸이 하나라도 있도록 가중치 합이 1 이상인지 확인한다
        int totalWeight = TotalWeight;
        if (totalWeight < 1)
        {
            errors.Add($"룰렛 가중치의 합은 1 이상이어야 합니다. 지금 {totalWeight}입니다.");
        }

        return errors;
    }

    // roll(0 이상 TotalWeight 미만)을 받아 칸 0부터 가중치를 누적해 roll < 누적값이 처음 참이 되는 칸 번호를 돌려준다
    public int PickIndex(int roll)
    {
        // 1단계: roll이 범위 안인지 확인한다
        int totalWeight = TotalWeight;
        if (roll < 0 || roll >= totalWeight)
        {
            throw new ArgumentOutOfRangeException(nameof(roll), roll, $"roll은 0 이상 {totalWeight} 미만이어야 합니다.");
        }

        // 2단계: 가중치를 누적하며 roll이 들어가는 칸을 찾는다. 가중치 0인 칸은 누적값이 늘지 않아 뽑히지 않는다
        int cumulative = 0;
        for (int i = 0; i < _slots.Count; i++)
        {
            cumulative += _slots[i].Weight;
            if (roll < cumulative)
            {
                return i;
            }
        }

        // 3단계: 가중치에 음수가 섞여 끝까지 못 찾으면 표가 잘못된 것이다
        throw new InvalidOperationException("룰렛 칸 표가 올바르지 않아 당첨 칸을 고를 수 없습니다.");
    }

    // Inspector에서 값을 바꿀 때마다 검사해 어긴 것이 있으면 경고한다
    private void OnValidate()
    {
        // 어긴 내용을 한 줄씩 경고로 남긴다
        foreach (string error in Validate())
        {
            Debug.LogWarning($"[{name}] {error}", this);
        }
    }
}
