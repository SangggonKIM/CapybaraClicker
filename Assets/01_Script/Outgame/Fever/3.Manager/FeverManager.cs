using System;
using UnityEngine;

// Fever를 만들어 들고 클릭을 넘기고 이벤트로 알리는 매니저
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _spec;

    private Fever _fever;

    // 피버 상태
    public IReadOnlyFever Fever => _fever;

    // 게이지가 바뀌면 바뀐 피버 상태를 담아 알린다
    public event Action<IReadOnlyFever> OnGaugeChanged;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 한다
        base.Awake();

        // 기획 값 에셋이 연결됐는지 확인한다
        if (_spec == null)
        {
            throw new InvalidOperationException("FeverManager에 FeverSpecSO가 연결되지 않았습니다.");
        }

        // 기획 값으로 피버를 만든다
        _fever = new Fever(_spec.Spec);
    }

    // 플레이어 클릭 하나를 게이지에 넣고, 게이지가 바뀌었으면 OnGaugeChanged를 낸다
    public void AddClick()
    {
        // 클릭을 넣기 전 게이지를 기억한다
        int before = _fever.GaugeCount;

        // 클릭을 게이지에 넣는다
        _fever.TryAddClick();

        // 게이지가 바뀌었을 때만 알린다
        if (_fever.GaugeCount != before)
        {
            OnGaugeChanged?.Invoke(_fever);
        }
    }
}
