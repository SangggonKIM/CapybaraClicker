using DG.Tweening;
using UnityEngine;

public class FlashFeedback : MonoBehaviour, IFeedback
{
    [Header("그림")]

    [SerializeField] private Transform _visual;
    [Header("번쩍임")]

    [SerializeField] private Color _flashColor = Color.red;
    [SerializeField] private float _flashDuration = 0.2f;

    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;

    private void Awake()
    {
        _spriteRenderer = _visual.GetComponent<SpriteRenderer>();
        _originalColor = _spriteRenderer.color;
    }

    public void Play(ClickInfo clickInfo)
    {
        _spriteRenderer.DOKill();
        _spriteRenderer.color = _flashColor;
        _spriteRenderer.DOColor(_originalColor, _flashDuration);
    }
}
