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
        Refresh(CurrencyType.Gold);
        Refresh(CurrencyType.Gem);
    }

    private void OnDestroy()
    {
        // 매니저가 아직 있으면 구독을 해제한다
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void Refresh(CurrencyType type)
    {
        // 바뀐 종류의 글자만 다시 그린다. 골드는 큰 숫자를 줄여 적고 젬은 그대로 적는다
        switch (type)
        {
            case CurrencyType.Gold:
                _goldText.text = CurrencyManager.Instance.Get(type).ToFormattedString();
                break;
            case CurrencyType.Gem:
                _gemText.text = CurrencyManager.Instance.Get(type).ToString("N0");
                break;
        }
    }
}
