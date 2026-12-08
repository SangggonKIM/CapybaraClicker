using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 게이지의 Fill과 Percent를 게이지 값에 맞게 그리는 UI
public class UI_FeverGauge : MonoBehaviour
{
    // fillAmount = GaugeRatio
    [SerializeField] private Image _fill;

    // "{GaugePercent}%"
    [SerializeField] private TextMeshProUGUI _percent;

    // 피버가 시작되면 켠다
    [SerializeField] private GameObject _banner;

    // 평소 Fill 그림 (Main_FeverGaugeFill)
    [SerializeField] private Sprite _normalFillSprite;

    // 피버 중 Fill 그림 (FeverGaugeFill_Fever)
    [SerializeField] private Sprite _feverFillSprite;

    // 피버 중 Fill을 줄이는 트윈
    private Tween _fillTween;

    private void Start()
    {
        // 처음 값을 그린다
        HandleGaugeChanged(FeverManager.Instance.Fever);

        // 게이지 변경 알림을 구독한다
        FeverManager.Instance.OnGaugeChanged += HandleGaugeChanged;

        // 피버 시작 알림을 구독한다
        FeverManager.Instance.OnFeverStarted += HandleFeverStarted;

        // 피버 종료 알림을 구독한다
        FeverManager.Instance.OnFeverEnded += HandleFeverEnded;
    }

    private void OnDestroy()
    {
        // 남은 트윈을 멈춘다
        _fillTween?.Kill();

        // 매니저가 아직 있으면 구독을 해제한다
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverEnded -= HandleFeverEnded;
            FeverManager.Instance.OnGaugeChanged -= HandleGaugeChanged;
            FeverManager.Instance.OnFeverStarted -= HandleFeverStarted;
        }
    }

    private void HandleGaugeChanged(IReadOnlyFever fever)
    {
        // Fill 채움과 Percent 글자를 갱신한다
        _fill.fillAmount = fever.GaugeRatio;
        _percent.text = $"{fever.GaugePercent}%";
    }

    private void HandleFeverStarted(float duration)
    {
        // Fill 그림을 피버 그림으로 바꾸고 가득 채운다
        _fill.sprite = _feverFillSprite;
        _fill.fillAmount = 1f;

        // Percent를 MAX!로 바꾸고 Banner를 켠다
        _percent.text = "MAX!";
        _banner.SetActive(true);

        // 이전 트윈을 멈추고 Fill을 1에서 0으로 duration 동안 줄인다
        _fillTween?.Kill();
        _fillTween = _fill.DOFillAmount(0f, duration).SetEase(Ease.Linear);
    }

    private void HandleFeverEnded()
    {
        // 줄이던 트윈을 멈춘다
        _fillTween?.Kill();
        _fillTween = null;

        // Fill 그림을 평소 그림으로 되돌리고 비운다
        _fill.sprite = _normalFillSprite;
        _fill.fillAmount = 0f;

        // Percent를 0%로 바꾸고 Banner를 끈다
        _percent.text = "0%";
        _banner.SetActive(false);
    }
}
