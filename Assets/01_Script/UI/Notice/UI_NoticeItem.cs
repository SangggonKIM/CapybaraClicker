using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록의 한 줄. 공지 하나를 받아 종류 태그, 제목, 내용을 그리고, 누르면 그 공지를 알린다.
public class UI_NoticeItem : MonoBehaviour
{
    // 루트의 Button
    [SerializeField] private Button _button;

    // 자식 Tag의 UI_NoticeTag
    [SerializeField] private UI_NoticeTag _tag;

    // 자식 TitleText
    [SerializeField] private TMP_Text _titleText;

    // 자식 DescriptionText
    [SerializeField] private TMP_Text _descriptionText;

    // 자식 UnreadDot. 읽음 표시는 이번 범위가 아니라 늘 꺼 둔다
    [SerializeField] private GameObject _unreadDot;

    // 이 줄이 그리고 있는 공지
    private Notice _notice;

    // 이 줄을 눌렀을 때 부를 함수
    private Action<Notice> _onClicked;

    private void Awake()
    {
        // 1단계: Inspector 연결을 확인한다
        if (_button == null || _tag == null || _titleText == null || _descriptionText == null || _unreadDot == null)
        {
            throw new InvalidOperationException("UI_NoticeItem에 Button, Tag, TitleText, DescriptionText, UnreadDot이 모두 연결되어야 합니다.");
        }

        // 2단계: 버튼을 연결한다
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    // 공지 하나를 이 줄에 그리고, 눌렀을 때 부를 함수를 기억한다
    public void Bind(Notice notice, Action<Notice> onClicked)
    {
        // 1단계: 공지와 누름 처리를 기억한다
        _notice = notice;
        _onClicked = onClicked;

        // 2단계: 종류 태그, 제목, 내용을 넣고 읽음 표시는 끈다
        _tag.Show(notice.Type);
        _titleText.text = notice.Title;
        _descriptionText.text = notice.Description;
        _unreadDot.SetActive(false);
    }

    // 누르면 이 줄의 공지를 알린다
    private void OnButtonClicked()
    {
        _onClicked?.Invoke(_notice);
    }
}
