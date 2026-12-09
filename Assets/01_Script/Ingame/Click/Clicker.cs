using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 클릭을 하면 카피바라를 때리는 클리커. 누른 자리를 UI가 가리고 있으면 때리지 않는다
public class Clicker : MonoBehaviour
{
    // UI 레이캐스트 결과를 담아 두는 목록 (클릭마다 새로 만들지 않는다)
    private readonly List<RaycastResult> _uiHits = new List<RaycastResult>();

    private void Update()
    {
        // 클릭을 처리한다
        HandleClick();
    }

    private void HandleClick()
    {
        // 이번 프레임에 누름이 끝났는지 확인한다
        if (!TryGetReleasedScreenPosition(out Vector2 screenPosition))
        {
            return;
        }

        // 누른 자리를 팝업 같은 UI가 가리고 있으면 카피바라를 때리지 않는다
        if (IsBlockedByUI(screenPosition))
        {
            return;
        }

        // 스크린 좌표를 월드 좌표로 바꾼다
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 누른 자리에 카피바라가 있으면 그 자리를 때린다
        if (TryFindCapybara(worldPosition, out Capybara capybara))
        {
            capybara.Hit(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual);
        }
    }

    private bool TryGetReleasedScreenPosition(out Vector2 screenPosition)
    {
        // 포인터가 없거나 이번 프레임에 떼지 않았으면 실패
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            screenPosition = default;
            return false;
        }

        // 뗀 순간의 스크린 좌표를 돌려준다
        screenPosition = pointer.position.ReadValue();
        return true;
    }

    private bool IsBlockedByUI(Vector2 screenPosition)
    {
        // EventSystem이 없으면 막을 UI도 없다
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            return false;
        }

        // 뗀 자리에 레이캐스트를 받는 UI가 하나라도 있으면 가려진 것이다
        PointerEventData pointerData = new PointerEventData(eventSystem) { position = screenPosition };
        _uiHits.Clear();
        eventSystem.RaycastAll(pointerData, _uiHits);
        return _uiHits.Count > 0;
    }

    private bool TryFindCapybara(Vector2 worldPosition, out Capybara capybara)
    {
        // 그 자리의 콜라이더를 찾는다
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            capybara = null;
            return false;
        }

        // 콜라이더에 카피바라가 붙어 있는지 확인한다
        return hitCollider.TryGetComponent(out capybara);
    }
}