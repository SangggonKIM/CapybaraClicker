using UnityEngine;
using UnityEngine.InputSystem;

// 클릭을 하면 카피바라를 때리는 클리커
public class Clicker : MonoBehaviour
{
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