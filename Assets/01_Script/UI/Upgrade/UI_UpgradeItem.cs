using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄을 그리는 UI. 고른 종류의 레벨이 바뀔 때만 다시 그린다.
public class UI_UpgradeItem : MonoBehaviour
{
    private const string MaxCostText = "MAX";

    [SerializeField] private UpgradeType _type;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUseCase;

    private void Start()
    {
        // 구매 유스케이스를 만든다
        _purchaseUseCase = new PurchaseUpgradeUseCase();

        // 레벨·재화 변경 알림을 구독하고 구매 버튼을 연결한다
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 처음 모습을 그린다
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 줄의 종류가 아니면 무시한다
        if (upgrade.Type != _type)
        {
            return;
        }

        // 이 줄의 종류가 바뀌었으니 다시 그린다
        Refresh(upgrade);
    }

    private void OnCurrencyChanged(Currency currency)
    {
        // 재화가 바뀌면 살 수 있는지 다시 확인해 그린다
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        // 1단계: 레벨과 이름을 적는다
        _levelText.text = $"Lv.{upgrade.Level}";
        _nameText.text = upgrade.Spec.Name;

        // 2단계: 설명 형식의 {0}에 지금 효과를 넣어 적는다
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        // 3단계: 최대 레벨이면 MAX, 아니면 다음 레벨의 비용을 적는다
        _costText.text = upgrade.IsMaxLevel ? MaxCostText : upgrade.Cost.ToFormattedString();

        // 4단계: 유스케이스가 살 수 있다고 할 때만 구매 버튼을 켠다
        _buyButton.interactable = _purchaseUseCase.CanExecute(_type);
    }

    private void OnBuyButtonClicked()
    {
        // 구매 규칙은 유스케이스에 맡긴다 (결과는 이벤트로 화면에 반영된다)
        _purchaseUseCase.Execute(_type);
    }
}
