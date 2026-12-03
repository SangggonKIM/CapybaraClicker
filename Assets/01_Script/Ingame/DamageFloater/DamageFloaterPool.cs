using System.Collections.Generic;
using UnityEngine;

// 대미지 플로터를 미리 만들어 두고 재사용하는 풀 (씬에 하나만 존재)
public class DamageFloaterPool : SingletonBehaviour<DamageFloaterPool>
{
    [Header("풀")]
    [SerializeField] private DamageFloater _floaterPrefab;
    [SerializeField] private int _maxCount = 30;

    private readonly Stack<DamageFloater> _inactive = new Stack<DamageFloater>();
    private int _totalCount;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 한다
        base.Awake();

        // 프리팹 칸이 비어 있으면 오류를 남긴다
        if (_floaterPrefab == null)
        {
            Debug.LogError($"{name}의 DamageFloaterPool에 Floater Prefab이 연결되지 않았습니다.", this);
        }
    }

    public DamageFloater Get()
    {
        // 프리팹이 없으면 꺼낼 수 없다
        if (_floaterPrefab == null)
        {
            return null;
        }

        // 쉬고 있는 플로터가 있으면 꺼내 쓴다
        if (_inactive.Count > 0)
        {
            DamageFloater reused = _inactive.Pop();
            reused.gameObject.SetActive(true);
            return reused;
        }

        // 최대 개수에 도달했으면 더 만들지 않는다
        if (_totalCount >= _maxCount)
        {
            return null;
        }

        // 최대 개수 전이면 새로 만들어 이 풀 아래에 둔다
        DamageFloater created = Instantiate(_floaterPrefab, transform);
        created.Init(this);
        _totalCount++;
        return created;
    }

    public void Release(DamageFloater floater)
    {
        // 끄고 쉬는 목록에 돌려놓는다
        floater.gameObject.SetActive(false);
        _inactive.Push(floater);
    }
}
