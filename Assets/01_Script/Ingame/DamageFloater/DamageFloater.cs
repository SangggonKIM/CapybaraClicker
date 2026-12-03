using DG.Tweening;
using TMPro;
using UnityEngine;

// 맞은 자리에 대미지 숫자를 띄워 올리고 흐려지면 스스로 풀로 돌아가는 플로터
public class DamageFloater : MonoBehaviour
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("손 클릭 (Manual)")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;

    [Header("오리 공격 (Auto)")]
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나옴")]
    [SerializeField] private float _popStartRatio = 0.3f;
    [SerializeField] private float _popDuration = 0.2f;

    [Header("떠오름")]
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _riseDuration = 0.8f;

    [Header("흐려짐")]
    [SerializeField] private float _fadeDelay = 0.4f;

    private Sequence _sequence;
    private DamageFloaterPool _pool;

    public void Init(DamageFloaterPool pool)
    {
        // 끝났을 때 돌아갈 풀을 기억한다
        _pool = pool;
    }

    private void Awake()
    {
        // 글자 칸이 비어 있으면 오류를 남긴다
        if (_damageText == null)
        {
            Debug.LogError($"{name}의 DamageFloater에 Damage Text가 연결되지 않았습니다.", this);
        }
    }

    private void OnDestroy()
    {
        // 오브젝트가 먼저 사라지면 남은 Tween을 끊는다
        _sequence?.Kill();
    }

    public void Show(ClickInfo clickInfo)
    {
        // 글자 칸이 비어 있으면 띄우지 않고 풀로 돌려보낸다
        if (_damageText == null)
        {
            _pool.Release(this);
            return;
        }

        // 클릭 종류에 맞는 색과 크기를 고른다
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 맞은 자리에 대미지를 적는다
        transform.position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, transform.position.z);
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;

        // 진행 중인 연출을 끊고 작은 크기에서 시작한다
        _sequence?.Kill();
        transform.localScale = Vector3.one * (targetScale * _popStartRatio);

        // 튀어나오면서 위로 오르고, 중간부터 흐려지게 엮는다
        float fadeDuration = Mathf.Max(0f, _riseDuration - _fadeDelay);
        _sequence = DOTween.Sequence();
        _sequence.Append(transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Join(transform.DOMoveY(transform.position.y + _riseDistance, _riseDuration).SetEase(Ease.OutQuad));
        _sequence.Insert(_fadeDelay, DOTween.ToAlpha(() => _damageText.color, value => _damageText.color = value, 0f, fadeDuration));

        // 끝나면 풀로 돌려보낸다
        _sequence.OnComplete(() => _pool.Release(this));
    }
}
