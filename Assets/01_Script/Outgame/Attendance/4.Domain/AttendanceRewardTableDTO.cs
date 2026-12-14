using System;
using System.Collections.Generic;
using UnityEngine;

// 서버가 주는 출석 보상 한 칸의 JSON 모양 (JsonUtility가 채우므로 필드 이름이 JSON 키와 같아야 한다)
[Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public int amount;
}

// 서버가 주는 출석 보상 표의 JSON 모양. 7칸의 Currency 목록으로 바꿔 준다.
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> data;

    // 일차(1~7) 순서의 Currency 7개로 바꾼다. 표가 올바르지 않으면 false와 이유를 돌려준다.
    public bool TryToCurrencies(out Currency[] currencies, out string error)
    {
        currencies = null;

        // 1단계: 목록이 있고 정해진 칸 수인지 확인한다
        int count = data == null ? 0 : data.Count;
        if (count != AttendanceRewardTableSO.DayCount)
        {
            error = $"출석 보상 표는 {AttendanceRewardTableSO.DayCount}칸이어야 합니다. 지금 {count}칸입니다.";
            return false;
        }

        // 2단계: 칸마다 일차 자리에 Currency를 넣는다
        Currency[] result = new Currency[AttendanceRewardTableSO.DayCount];
        bool[] filled = new bool[AttendanceRewardTableSO.DayCount];
        foreach (AttendanceRewardDTO reward in data)
        {
            // 2-1: 항목이 비었거나 일차가 범위 밖이거나 이미 채운 일차면 실패한다
            if (reward == null || reward.day < 1 || reward.day > AttendanceRewardTableSO.DayCount)
            {
                error = $"출석 보상의 일차는 1부터 {AttendanceRewardTableSO.DayCount}까지여야 합니다.";
                return false;
            }

            if (filled[reward.day - 1])
            {
                error = $"출석 보상의 {reward.day}일차가 중복되었습니다.";
                return false;
            }

            // 2-2: 종류 문자열을 enum으로 바꾸고, 종류·금액 검증은 Currency 생성자에 맡긴다
            if (!Enum.TryParse(reward.type, out CurrencyType currencyType))
            {
                error = $"{reward.day}일차의 재화 종류 '{reward.type}'를 알 수 없습니다.";
                return false;
            }

            try
            {
                result[reward.day - 1] = new Currency(currencyType, reward.amount);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                error = $"{reward.day}일차의 보상이 올바르지 않습니다. {exception.Message}";
                return false;
            }

            filled[reward.day - 1] = true;
        }

        // 3단계: 일차 순서대로 채운 목록을 돌려준다
        currencies = result;
        error = null;
        return true;
    }
}
