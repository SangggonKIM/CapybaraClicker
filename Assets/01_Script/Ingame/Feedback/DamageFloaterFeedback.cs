using UnityEngine;

// 카피바라를 때리면 맞은 자리 근처에 랜덤한 오프셋으로 대미지 숫자를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("플로터")]
    [SerializeField] private DamageFloater _floaterPrefab;

    [Header("랜덤 오프셋 (±범위)")]
    [SerializeField] private float _offsetRangeX = 0.4f;
    [SerializeField] private float _offsetRangeY = 0.2f;

    private void Awake()
    {
        // 플로터 프리팹 칸이 비어 있으면 오류를 남긴다
        if (_floaterPrefab == null)
        {
            Debug.LogError($"{name}의 DamageFloaterFeedback에 Floater Prefab이 연결되지 않았습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 띄우지 않는다
        if (_floaterPrefab == null)
        {
            return;
        }

        // 맞은 자리에 랜덤한 오프셋을 더한 정보를 새로 만든다
        Vector2 offset = new Vector2(
            Random.Range(-_offsetRangeX, _offsetRangeX),
            Random.Range(-_offsetRangeY, _offsetRangeY));
        ClickInfo shifted = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 플로터를 만들어 숫자를 띄운다
        DamageFloater floater = Instantiate(_floaterPrefab);
        floater.Show(shifted);
    }
}
