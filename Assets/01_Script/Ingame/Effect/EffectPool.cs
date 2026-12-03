using System.Collections.Generic;
using UnityEngine;

// 파티클 이펙트를 미리 만들어 두고 재사용하는 풀 (씬에 하나만 존재)
public class EffectPool : SingletonBehaviour<EffectPool>
{
    [Header("풀")]
    [SerializeField] private ParticleSystem _effectPrefab;
    [SerializeField] private int _maxCount = 20;

    private readonly Stack<ParticleSystem> _inactive = new Stack<ParticleSystem>();
    private readonly List<ParticleSystem> _active = new List<ParticleSystem>();
    private int _totalCount;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 한다
        base.Awake();

        // 프리팹 칸이 비어 있으면 오류를 남긴다
        if (_effectPrefab == null)
        {
            Debug.LogError($"{name}의 EffectPool에 Effect Prefab이 연결되지 않았습니다.", this);
        }
    }

    private void Update()
    {
        // 재생이 끝난 이펙트를 풀로 돌려보낸다 (뒤에서부터 돌아야 지워도 순서가 안 꼬인다)
        for (int i = _active.Count - 1; i >= 0; i--)
        {
            ParticleSystem effect = _active[i];
            if (!effect.IsAlive(true))
            {
                Release(effect, i);
            }
        }
    }

    public ParticleSystem Get()
    {
        // 프리팹이 없으면 꺼낼 수 없다
        if (_effectPrefab == null)
        {
            return null;
        }

        // 쉬고 있는 이펙트가 있으면 꺼내 쓴다
        ParticleSystem effect;
        if (_inactive.Count > 0)
        {
            effect = _inactive.Pop();
        }
        else if (_totalCount < _maxCount)
        {
            // 최대 개수 전이면 새로 만들어 이 풀 아래에 두고, 스스로 지워지지 않게 한다
            effect = Instantiate(_effectPrefab, transform);
            ParticleSystem.MainModule main = effect.main;
            main.stopAction = ParticleSystemStopAction.None;
            _totalCount++;
        }
        else
        {
            // 최대 개수에 도달했으면 꺼낼 게 없다
            return null;
        }

        // 켜서 사용 중 목록에 넣는다
        effect.gameObject.SetActive(true);
        _active.Add(effect);
        return effect;
    }

    private void Release(ParticleSystem effect, int activeIndex)
    {
        // 사용 중 목록에서 빼고, 끄고, 쉬는 목록에 돌려놓는다
        _active.RemoveAt(activeIndex);
        effect.gameObject.SetActive(false);
        _inactive.Push(effect);
    }
}
