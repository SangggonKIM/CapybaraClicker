using UnityEngine;

// 카피바라를 때리면 맞은 자리 근처에 랜덤한 오프셋으로 대미지 숫자를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("랜덤 오프셋 (±범위)")]
    [SerializeField] private float _offsetRangeX = 0.4f;
    [SerializeField] private float _offsetRangeY = 0.2f;

    public void Play(ClickInfo clickInfo)
    {
        // 풀이 없으면 띄우지 않는다
        if (DamageFloaterPool.Instance == null)
        {
            Debug.LogError("씬에 DamageFloaterPool이 없습니다.", this);
            return;
        }

        // 풀에서 플로터를 꺼낸다 (최대 개수에 도달해 꺼낼 게 없으면 건너뛴다)
        DamageFloater floater = DamageFloaterPool.Instance.Get();
        if (floater == null)
        {
            return;
        }

        // 맞은 자리에 랜덤한 오프셋을 더한 정보를 새로 만든다
        Vector2 offset = new Vector2(
            Random.Range(-_offsetRangeX, _offsetRangeX),
            Random.Range(-_offsetRangeY, _offsetRangeY));
        ClickInfo shifted = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 숫자를 띄운다
        floater.Show(shifted);
    }
}
