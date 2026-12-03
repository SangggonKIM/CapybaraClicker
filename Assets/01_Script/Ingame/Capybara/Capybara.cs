using UnityEngine;
using DG.Tweening;

// 클릭을하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    // 카피바라를 때리는 방법
    // 1. 사용자: 마우스 클릭
    // 2. 오리:    자동 클릭
    // 3. 스페이스바:   클릭
    // 그리고 이 모든 것은 상호작용에 의해서 이루어지는것

    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        // 피격 연출을 관리하는 컨테이너를 찾는다
        _feedbackContainer = GetComponentInChildren<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 콘솔에 대미지를 남긴다
        Debug.Log($"카피바라를 때렸다! 대미지 {damage}");

        // 대미지만큼 골드를 얻는다
        GameManager.Instance.AddGold(damage);

        // 이번 타격 정보를 묶는다
        var clickInfo = new ClickInfo(damage, hitPosition, clickType);

        // 피격 연출에 타격 정보를 넘겨 재생한다
        _feedbackContainer.Play(clickInfo);

        // 3. Sound
        // 4. Camera
        // 5. Damage
        // 6. Fever
        // 10개 정도
    }
}
