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

    // 이슈 2에서 켜고 끈다. 이슈 1에서는 연결만 한다
    [SerializeField] private GameObject _banner;

    private void Start()
    {
        // 처음 값을 그린다
        HandleGaugeChanged(FeverManager.Instance.Fever);

        // 게이지 변경 알림을 구독한다
        FeverManager.Instance.OnGaugeChanged += HandleGaugeChanged;
    }

    private void OnDestroy()
    {
        // 매니저가 아직 있으면 구독을 해제한다
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnGaugeChanged -= HandleGaugeChanged;
        }
    }

    private void HandleGaugeChanged(IReadOnlyFever fever)
    {
        // Fill 채움과 Percent 글자를 갱신한다
        _fill.fillAmount = fever.GaugeRatio;
        _percent.text = $"{fever.GaugePercent}%";
    }
}
