using UnityEngine;

// 자신과 자식에 붙은 피드백을 모아 한 번에 재생하는 클래스
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자신과 자식에 붙은 모든 피드백을 모은다
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Play(ClickInfo clickInfo)
    {
        // 모은 피드백에 타격 정보를 넘겨 차례로 재생한다
        foreach (var feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}
