using TMPro;
using UnityEngine;

// 골드와 젬이 바뀔 때만 화면의 재화 글자를 다시 그리는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    // 종류별로 화면 갱신을 잠시 멈췄는지 (룰렛 휠이 멈추기 전까지 결과를 숨길 때 쓴다)
    private readonly bool[] _held = new bool[(int)CurrencyType.Count];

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

    // 이 종류의 글자를 Release할 때까지 다시 그리지 않는다. 재화 값은 그대로 바뀌고 화면만 멈춘다
    public void Hold(CurrencyType type)
    {
        _held[(int)type] = true;
    }

    // 멈춘 종류를 풀고 지금 값을 한 번 그린다
    public void Release(CurrencyType type)
    {
        // 1단계: 멈추지 않은 종류면 할 일이 없다
        if (!_held[(int)type])
        {
            return;
        }

        // 2단계: 멈춤을 풀고 매니저의 지금 값으로 다시 그린다
        _held[(int)type] = false;
        if (CurrencyManager.Instance != null)
        {
            Refresh(CurrencyManager.Instance.Get(type));
        }
    }

    private void Refresh(Currency currency)
    {
        // 멈춘 종류는 그리지 않는다
        if (_held[(int)currency.Type])
        {
            return;
        }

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
