using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 상세 창. 공지 목록에서 고른 공지의 종류 태그, 제목, 내용을 보여 준다.
// "목록으로"는 이 창만 닫아 목록으로 돌아가고, 닫기 버튼은 목록 창까지 함께 닫는다.
public class UI_NoticeDetailPopup : MonoBehaviour
{
    // 내용이 비어 있을 때 보여 주는 문구
    private const string EmptyBodyMessage = "내용이 없습니다.";

    // Window/Tag의 UI_NoticeTag
    [SerializeField] private UI_NoticeTag _tag;

    // Window/Subject
    [SerializeField] private TMP_Text _subjectText;

    // ContentBox/BodyScroll/Viewport/Content/Body
    [SerializeField] private TMP_Text _bodyText;

    // ContentBox/BodyScroll
    [SerializeField] private ScrollRect _bodyScroll;

    // Window/ListButton, Window/CloseButton
    [SerializeField] private Button _listButton;
    [SerializeField] private Button _closeButton;

    // 닫기 버튼을 누르면 함께 닫을 공지 목록 창
    [SerializeField] private UI_NoticePopup _listPopup;

    private void Awake()
    {
        // 1단계: Inspector 연결을 확인한다
        if (_tag == null || _subjectText == null || _bodyText == null || _bodyScroll == null
            || _listButton == null || _closeButton == null || _listPopup == null)
        {
            throw new InvalidOperationException("UI_NoticeDetailPopup의 Inspector 연결이 빠졌습니다.");
        }

        // 2단계: 버튼을 연결한다
        _listButton.onClick.AddListener(Close);
        _closeButton.onClick.AddListener(CloseAll);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다
        if (_listButton != null)
        {
            _listButton.onClick.RemoveListener(Close);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(CloseAll);
        }
    }

    // 공지 하나를 채워 창을 열고 내용을 맨 위로 올린다
    public void Open(Notice notice)
    {
        // 1단계: 창을 켠다. 처음 열 때 Awake가 돌아 연결을 확인한다
        gameObject.SetActive(true);

        // 2단계: 종류 태그, 제목, 내용을 넣는다. 내용이 없으면 안내 문구를 넣는다
        _tag.Show(notice.Type);
        _subjectText.text = notice.Title;
        _bodyText.text = string.IsNullOrWhiteSpace(notice.Description) ? EmptyBodyMessage : notice.Description;

        // 3단계: 내용 길이에 맞게 레이아웃을 바로 다시 잡고 맨 위로 올린다
        Canvas.ForceUpdateCanvases();
        _bodyScroll.verticalNormalizedPosition = 1f;
    }

    // 이 창만 닫아 목록으로 돌아간다
    public void Close()
    {
        gameObject.SetActive(false);
    }

    // 이 창과 공지 목록 창을 함께 닫는다
    private void CloseAll()
    {
        Close();
        _listPopup.Close();
    }
}
