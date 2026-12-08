using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 7칸의 보상 목록을 들고 있는 ScriptableObject. Create 메뉴에서 에셋을 만든다.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    // 보상 표의 칸 수
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    // 보상 목록 (읽기 전용)
    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    // 칸 수가 DayCount가 아니면 몇 칸인지 적은 예외를 던진다. 금액은 검사하지 않는다.
    public void Validate()
    {
        // 1단계: 목록이 없으면 0칸으로 본다.
        int count = _rewards == null ? 0 : _rewards.Count;

        // 2단계: 칸 수가 정해진 수와 다르면 실제 칸 수를 적어 알린다.
        if (count != DayCount)
        {
            throw new InvalidOperationException($"출석 보상 표는 {DayCount}칸이어야 합니다. 지금 {count}칸입니다.");
        }
    }
}
