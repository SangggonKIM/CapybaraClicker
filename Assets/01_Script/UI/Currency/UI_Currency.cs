using TMPro;
using UnityEngine;

// 골드와 젬이 바뀔 때만 화면의 재화 글자를 다시 그리는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경 알림을 구독하고 처음 값을 그린다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        Refresh(CurrencyManager.Instance.Get(CurrencyType.Gold));
        Refresh(CurrencyManager.Instance.Get(CurrencyType.Gem));
    }

    private void OnDestroy()
    {
        // 매니저가 아직 있으면 구독을 해제한다
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void Refresh(Currency currency)
    {
        // 바뀐 종류의 글자만 다시 그린다
        switch (currency.Type)
        {
            case CurrencyType.Gold:
                _goldText.text = currency.ToFormattedString();
                break;
            case CurrencyType.Gem:
                _gemText.text = currency.ToFormattedString();
                break;
        }
    }
}
