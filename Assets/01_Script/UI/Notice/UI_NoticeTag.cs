using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 종류 태그. 종류에 따라 태그 이미지와 글자(공지, 이벤트, 업데이트)를 바꾼다. 공지 목록 줄과 상세 창이 함께 쓴다.
public class UI_NoticeTag : MonoBehaviour
{
    // 이 오브젝트의 Image
    [SerializeField] private Image _image;

    // 자식 글자(목록 줄은 TypeText, 상세 창은 Label)
    [SerializeField] private TMP_Text _label;

    // 종류별 태그 이미지
    [SerializeField] private Sprite _noticeSprite;
    [SerializeField] private Sprite _eventSprite;
    [SerializeField] private Sprite _updateSprite;

    // 종류에 맞는 태그를 보여 준다
    public void Show(NoticeType type)
    {
        // 1단계: Inspector 연결을 확인한다
        if (_image == null || _label == null)
        {
            throw new InvalidOperationException("UI_NoticeTag에 Image와 글자가 모두 연결되어야 합니다.");
        }

        // 2단계: 종류에 맞는 이미지와 글자를 넣는다
        _image.sprite = GetSprite(type);
        _label.text = GetLabel(type);
    }

    // 종류에 맞는 태그 글자를 돌려준다
    private static string GetLabel(NoticeType type)
    {
        switch (type)
        {
            case NoticeType.Notice:
                return "공지";
            case NoticeType.Event:
                return "이벤트";
            case NoticeType.Update:
                return "업데이트";
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "태그 글자가 정해지지 않은 공지 종류입니다.");
        }
    }

    // 종류에 맞는 태그 이미지를 돌려준다
    private Sprite GetSprite(NoticeType type)
    {
        switch (type)
        {
            case NoticeType.Notice:
                return _noticeSprite;
            case NoticeType.Event:
                return _eventSprite;
            case NoticeType.Update:
                return _updateSprite;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "태그 이미지가 정해지지 않은 공지 종류입니다.");
        }
    }
}
