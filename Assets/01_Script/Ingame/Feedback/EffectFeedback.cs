using UnityEngine;

// 수동 클릭으로 카피바라를 때리면 맞은 자리에 풀에서 꺼낸 파티클 이펙트를 재생하는 피드백
public class EffectFeedback : MonoBehaviour, IFeedback
{
    public void Play(ClickInfo clickInfo)
    {
        // 수동 클릭이 아니면 이펙트를 띄우지 않는다
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 풀이 없으면 띄우지 않는다
        if (EffectPool.Instance == null)
        {
            Debug.LogError("씬에 EffectPool이 없습니다.", this);
            return;
        }

        // 풀에서 이펙트를 꺼낸다 (최대 개수에 도달해 꺼낼 게 없으면 건너뛴다)
        ParticleSystem effect = EffectPool.Instance.Get();
        if (effect == null)
        {
            return;
        }

        // 맞은 자리로 옮기고 처음부터 재생한다 (z는 이펙트가 가진 값을 유지한다)
        Vector3 position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, effect.transform.position.z);
        effect.transform.position = position;
        effect.Clear(true);
        effect.Play(true);
    }
}
