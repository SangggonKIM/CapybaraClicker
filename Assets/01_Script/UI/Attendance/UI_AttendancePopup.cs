using System;
using UnityEngine;
using UnityEngine.UI;

// 출석 창을 열고 닫고, 보상 표로 7칸을 채우는 UI.
public class UI_AttendancePopup : MonoBehaviour
{
    // 이슈 2에서 AttendanceManager 쪽으로 옮긴다
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 루트의 CanvasGroup. 열고 닫을 때 알파와 입력을 함께 바꾼다
    [SerializeField] private CanvasGroup _canvasGroup;

    // HUD의 AttendanceButton
    [SerializeField] private Button _openButton;

    // CloseButton
    [SerializeField] private Button _closeButton;

    // Slot1~Slot7 순서
    [SerializeField] private UI_AttendanceSlot[] _slots;

    private void Start()
    {
        // 1단계: Inspector 연결과 보상 표를 확인한다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("UI_AttendancePopup에 AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        if (_slots == null || _slots.Length != AttendanceRewardTableSO.DayCount)
        {
            int slotCount = _slots == null ? 0 : _slots.Length;
            throw new InvalidOperationException($"UI_AttendancePopup의 칸은 {AttendanceRewardTableSO.DayCount}개여야 합니다. 지금 {slotCount}개입니다.");
        }

        _rewardTable.Validate();

        // 2단계: 보상 표로 칸을 채운다.
        FillSlots();

        // 3단계: 열기·닫기 버튼을 연결한다.
        _openButton.onClick.AddListener(Open);
        _closeButton.onClick.AddListener(Close);

        // 4단계: 닫힌 상태로 시작한다.
        Close();
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다
        if (_openButton != null)
        {
            _openButton.onClick.RemoveListener(Open);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }
    }

    // 창을 연다.
    public void Open()
    {
        SetVisible(true);
    }

    // 창을 닫는다.
    public void Close()
    {
        SetVisible(false);
    }

    // 보이기와 입력 받기를 함께 켜거나 끈다. 닫힌 창이 뒤의 HUD 입력을 막지 않게 한다.
    private void SetVisible(bool visible)
    {
        _canvasGroup.alpha = visible ? 1f : 0f;
        _canvasGroup.blocksRaycasts = visible;
        _canvasGroup.interactable = visible;
    }

    // 보상 표의 칸마다 칸 UI에 일차와 보상을 넘긴다.
    private void FillSlots()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            // i번째 칸은 i + 1일차다
            _slots[i].SetReward(i + 1, _rewardTable.Rewards[i].ToCurrency());
        }
    }
}
