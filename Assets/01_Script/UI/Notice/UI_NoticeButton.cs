using System;
using UnityEngine;
using UnityEngine.UI;

// HUD의 공지 버튼. 누르면 공지 목록 창을 연다.
public class UI_NoticeButton : MonoBehaviour
{
    // 루트의 Button
    [SerializeField] private Button _button;

    // HUD 안의 UI_NoticePopup
    [SerializeField] private UI_NoticePopup _popup;

    private void Start()
    {
        // 1단계: Inspector 연결을 확인한다
        if (_button == null || _popup == null)
        {
            throw new InvalidOperationException("UI_NoticeButton에 Button과 UI_NoticePopup이 모두 연결되어야 합니다.");
        }

        // 2단계: 버튼을 연결한다
        _button.onClick.AddListener(OnClicked);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClicked);
        }
    }

    // 누르면 공지 목록 창을 연다
    private void OnClicked()
    {
        _popup.Open();
    }
}
