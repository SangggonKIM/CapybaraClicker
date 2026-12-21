using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록 창. 열고 닫고, NoticeManager의 공지 목록이 바뀔 때마다 UI_NoticeItem으로 목록을 다시 그린다.
// 아직 못 읽었거나, 읽기에 실패했거나, 공지가 없으면 목록 대신 안내 문구를 보여 준다.
public class UI_NoticePopup : MonoBehaviour
{
    // 처음 읽기 전에 보여 주는 문구
    private const string LoadingMessage = "공지를 불러오는 중...";

    // 한 번도 읽지 못했을 때 보여 주는 문구
    private const string LoadFailedMessage = "공지를 불러오지 못했습니다.";

    // 읽었지만 공지가 하나도 없을 때 보여 주는 문구
    private const string EmptyMessage = "등록된 공지가 없습니다.";

    // Window/NoticeList의 ScrollRect
    [SerializeField] private ScrollRect _scrollRect;

    // NoticeList/Viewport/Content. 공지 줄을 이 아래에 만든다
    [SerializeField] private RectTransform _content;

    // UI_NoticeItem 프리팹
    [SerializeField] private UI_NoticeItem _itemPrefab;

    // Window/ErrorText
    [SerializeField] private TMP_Text _errorText;

    // Window/CloseButton
    [SerializeField] private Button _closeButton;

    // 공지 줄을 누르면 여는 상세 창
    [SerializeField] private UI_NoticeDetailPopup _detailPopup;

    // 만들어 둔 공지 줄. 목록이 줄면 지우지 않고 꺼 두었다가 다시 쓴다
    private readonly List<UI_NoticeItem> _items = new List<UI_NoticeItem>();

    private void Awake()
    {
        // 1단계: Inspector 연결을 확인한다
        if (_scrollRect == null || _content == null || _itemPrefab == null || _errorText == null || _closeButton == null || _detailPopup == null)
        {
            throw new InvalidOperationException("UI_NoticePopup에 NoticeList, Content, UI_NoticeItem 프리팹, ErrorText, CloseButton, UI_NoticeDetailPopup이 모두 연결되어야 합니다.");
        }

        // 2단계: 닫기 버튼을 연결한다
        _closeButton.onClick.AddListener(Close);
    }

    private void Start()
    {
        // 1단계: 공지 목록이 바뀌거나 읽기에 실패하면 다시 그리도록 구독한다
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged += Refresh;
            NoticeManager.Instance.OnNoticesLoadFailed += Refresh;
        }

        // 2단계: 지금 상태를 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        // 매니저가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged -= Refresh;
            NoticeManager.Instance.OnNoticesLoadFailed -= Refresh;
        }
    }

    // 창을 열고 목록을 맨 위로 올린다
    public void Open()
    {
        gameObject.SetActive(true);
        _scrollRect.verticalNormalizedPosition = 1f;
    }

    // 창을 닫는다
    public void Close()
    {
        gameObject.SetActive(false);
    }

    // 매니저의 현재 공지 목록으로 줄을 다시 그리고, 보여 줄 공지가 없으면 안내 문구를 띄운다
    private void Refresh()
    {
        // 1단계: 매니저가 있으면 지금 공지 목록을 가져온다
        NoticeManager manager = NoticeManager.Instance;
        IReadOnlyList<Notice> notices = manager != null ? manager.Notices : Array.Empty<Notice>();

        // 2단계: 필요한 만큼 줄을 만들고 공지를 채운 뒤, 남는 줄은 끈다
        for (int i = 0; i < notices.Count; i++)
        {
            if (i >= _items.Count)
            {
                _items.Add(Instantiate(_itemPrefab, _content));
            }

            _items[i].gameObject.SetActive(true);
            _items[i].Bind(notices[i], _detailPopup.Open);
        }

        for (int i = notices.Count; i < _items.Count; i++)
        {
            _items[i].gameObject.SetActive(false);
        }

        // 3단계: 보여 줄 공지가 없을 때만 상황에 맞는 안내 문구를 띄운다
        string message = GetEmptyMessage(manager, notices.Count);
        _errorText.gameObject.SetActive(message != null);
        if (message != null)
        {
            _errorText.text = message;
        }
    }

    // 목록 대신 보여 줄 안내 문구를 돌려준다. 공지가 있으면(마지막 읽기가 실패했더라도 이전 목록이 있으면) null이다
    private static string GetEmptyMessage(NoticeManager manager, int noticeCount)
    {
        if (noticeCount > 0)
        {
            return null;
        }

        // 한 번이라도 읽었으면 그때 공지가 없었던 것이므로, 그 뒤 읽기가 실패했어도 "없음"으로 보여 준다
        if (manager != null && manager.HasLoaded)
        {
            return EmptyMessage;
        }

        return manager == null || manager.IsLastLoadFailed ? LoadFailedMessage : LoadingMessage;
    }
}
