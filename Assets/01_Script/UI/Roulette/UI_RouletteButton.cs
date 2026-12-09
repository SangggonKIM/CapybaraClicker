using System;
using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼. 남은 횟수가 있으면 RedDot을 켜고, 누르면 룰렛 창을 연다.
public class UI_RouletteButton : MonoBehaviour
{
    // 루트의 Button
    [SerializeField] private Button _button;

    // 자식 RedDot
    [SerializeField] private GameObject _redDot;

    // 씬의 UI_RoulettePopup
    [SerializeField] private UI_RoulettePopup _popup;

    private void Start()
    {
        // 1단계: Inspector 연결을 확인한다
        if (_button == null || _redDot == null || _popup == null)
        {
            throw new InvalidOperationException("UI_RouletteButton에 Button, RedDot, UI_RoulettePopup이 모두 연결되어야 합니다.");
        }

        // 2단계: 버튼을 연결하고 룰렛 기록 변경을 구독한다
        _button.onClick.AddListener(OnClicked);
        RouletteManager.Instance.OnRouletteChanged += RefreshRedDot;

        // 3단계: 처음 상태를 그린다
        RefreshRedDot();
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClicked);
        }

        // 매니저가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= RefreshRedDot;
        }
    }

    // 누르면 룰렛 창을 열고, 열 때 날짜가 바뀌었을 수 있으니 RedDot도 다시 그린다
    private void OnClicked()
    {
        _popup.Open();
        RefreshRedDot();
    }

    // 남은 횟수가 1 이상이면 RedDot을 켜고, 0이면 끈다
    private void RefreshRedDot()
    {
        _redDot.SetActive(RouletteManager.Instance.RemainingCount > 0);
    }
}
