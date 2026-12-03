using UnityEngine;

// 카피바라를 때리면 맞은 자리에 지정한 파티클 이펙트를 만들어 재생하는 피드백
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트")]
    [SerializeField] private ParticleSystem _effectPrefab;

    [Header("재생할 클릭 종류")]
    [SerializeField] private bool _playOnManual = true;
    [SerializeField] private bool _playOnAuto = true;

    private void Awake()
    {
        // 이펙트 프리팹 칸이 비어 있으면 오류를 남긴다
        if (_effectPrefab == null)
        {
            Debug.LogError($"{name}의 EffectFeedback에 Effect Prefab이 연결되지 않았습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없거나 재생하지 않는 클릭 종류면 건너뛴다
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        if (_effectPrefab == null || (isManual && !_playOnManual) || (!isManual && !_playOnAuto))
        {
            return;
        }

        // 맞은 자리에 이펙트를 만든다 (z는 프리팹 값을 유지한다)
        Vector3 position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, _effectPrefab.transform.position.z);
        ParticleSystem effect = Instantiate(_effectPrefab, position, _effectPrefab.transform.rotation);

        // 재생이 끝나면 스스로 지워지게 하고 재생한다
        ParticleSystem.MainModule main = effect.main;
        main.stopAction = ParticleSystemStopAction.Destroy;
        effect.Play();
    }
}
