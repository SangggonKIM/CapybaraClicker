using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창을 열고 닫고, 매니저의 보상 표로 7칸을 채우고, 보상 받기를 연결하는 UI.
public class UI_AttendancePopup : MonoBehaviour
{
    // 루트의 CanvasGroup. 열고 닫을 때 알파와 입력을 함께 바꾼다
    [SerializeField] private CanvasGroup _canvasGroup;

    // HUD의 AttendanceButton
    [SerializeField] private Button _openButton;

    // CloseButton
    [SerializeField] private Button _closeButton;

    // Slot1~Slot7 순서
    [SerializeField] private UI_AttendanceSlot[] _slots;

    // ClaimButton
    [SerializeField] private Button _claimButton;

    // MessageText
    [SerializeField] private TextMeshProUGUI _messageText;

    private readonly ClaimAttendanceRewardUseCase _claimUseCase = new ClaimAttendanceRewardUseCase();

    private void Start()
    {
        // 1단계: Inspector 연결을 확인한다.
        if (_claimButton == null || _messageText == null)
        {
            throw new InvalidOperationException("UI_AttendancePopup에 ClaimButton 또는 MessageText가 연결되지 않았습니다.");
        }

        if (_slots == null || _slots.Length != AttendanceRewardTableSO.DayCount)
        {
            int slotCount = _slots == null ? 0 : _slots.Length;
            throw new InvalidOperationException($"UI_AttendancePopup의 칸은 {AttendanceRewardTableSO.DayCount}개여야 합니다. 지금 {slotCount}개입니다.");
        }

        // 2단계: 매니저의 보상 표로 칸을 채운다.
        FillSlots();

        // 3단계: 버튼을 연결하고 출석 상태 변경을 구독한다.
        _openButton.onClick.AddListener(Open);
        _closeButton.onClick.AddListener(Close);
        _claimButton.onClick.AddListener(OnClaimClicked);
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        AttendanceManager.Instance.OnRewardTableChanged += FillSlots;

        // 4단계: 받기 영역을 그리고 닫힌 상태로 시작한다.
        Refresh();
        Close();

        // 5단계: 오늘 아직 받지 않았으면 창을 자동으로 연다(한 번만 판단한다).
        if (AttendanceManager.Instance.CanClaimToday)
        {
            Open();
        }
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

        if (_claimButton != null)
        {
            _claimButton.onClick.RemoveListener(OnClaimClicked);
        }

        // 매니저가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
            AttendanceManager.Instance.OnRewardTableChanged -= FillSlots;
        }
    }

    // 창을 연다.
    public void Open()
    {
        Refresh();
        SetVisible(true);
    }

    // 창을 닫는다.
    public void Close()
    {
        SetVisible(false);
    }

    // 받기 버튼을 누르면 유스케이스에 맡긴다.
    private void OnClaimClicked()
    {
        _claimUseCase.Execute();
    }

    // 받을 수 있는지에 따라 ClaimButton과 MessageText를, 칸 상태에 따라 7칸을 다시 정한다.
    private void Refresh()
    {
        // 7칸의 상태를 매니저에서 받아 다시 그린다
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetState(AttendanceManager.Instance.GetSlotState(i + 1));
        }

        bool canClaim = AttendanceManager.Instance.CanClaimToday;
        _claimButton.interactable = canClaim;
        _messageText.text = canClaim ? "오늘 출석 보상을 받으세요." : "내일 다시 오세요.";
    }

    // 보이기와 입력 받기를 함께 켜거나 끈다. 닫힌 창이 뒤의 HUD 입력을 막지 않게 한다.
    private void SetVisible(bool visible)
    {
        _canvasGroup.alpha = visible ? 1f : 0f;
        _canvasGroup.blocksRaycasts = visible;
        _canvasGroup.interactable = visible;
    }

    // 매니저 보상 표의 칸마다 칸 UI에 일차와 보상을 넘긴다.
    private void FillSlots()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            // i번째 칸은 i + 1일차다
            _slots[i].SetReward(i + 1, AttendanceManager.Instance.GetReward(i + 1));
        }
    }
}
