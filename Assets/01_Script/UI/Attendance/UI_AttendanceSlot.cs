using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 칸 하나에 일차, 금액, 재화 아이콘을 그리는 UI.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _icon;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private GameObject _doneCover;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _readyBg;

    // 상태에 따라 오브젝트를 켜고 끈다: Claimed는 DoneCover·Check, Ready는 Highlight·ReadyBg, Pending은 모두 끈다
    public void SetState(AttendanceSlotState state)
    {
        // 상태에 맞는 오브젝트만 켠다
        _doneCover.SetActive(state == AttendanceSlotState.Claimed);
        _check.SetActive(state == AttendanceSlotState.Claimed);
        _highlight.SetActive(state == AttendanceSlotState.Ready);
        _readyBg.SetActive(state == AttendanceSlotState.Ready);
    }

    // 칸에 일차와 보상을 그린다. day는 1~7, reward는 이미 검증된 Currency다.
    public void SetReward(int day, Currency reward)
    {
        // 1단계: 일차가 1부터 칸 수 사이인지 확인한다.
        if (day < 1 || day > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"출석 칸의 일차는 1부터 {AttendanceRewardTableSO.DayCount}까지여야 합니다.");
        }

        // 2단계: 일차와 금액 글자를 채운다.
        _dayText.text = $"{day}일차";
        _amountText.text = reward.ToFormattedString();

        // 3단계: 재화 종류에 맞는 아이콘을 넣는다.
        _icon.sprite = reward.Type == CurrencyType.Gem ? _gemIcon : _goldIcon;
    }
}
