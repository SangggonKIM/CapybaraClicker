using System;
using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하는 저장소다. 키 앞에 이메일을 붙여 계정마다 따로 저장한다.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    private readonly string _email;

    public PlayerPrefsCurrencyRepository(string email)
    {
        // 이메일이 비어 있으면 계정을 구별할 수 없으니 만들 수 없다.
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public Currency Load(CurrencyType type)
    {
        // 1단계: 재화 종류별 키로 저장된 문자열을 읽는다.
        string saved = PlayerPrefs.GetString(MakeKey(type), string.Empty);

        // 2단계: 숫자로 읽히고 Currency로 만들 수 있는 값(0 이상, 유한)이면 그 값을 돌려준다.
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
            && !double.IsNaN(amount)
            && !double.IsInfinity(amount)
            && amount >= 0d)
        {
            return new Currency(type, amount);
        }

        // 3단계: 읽을 수 없거나 음수 같은 값이면 그 종류의 0을 돌려준다.
        return new Currency(type, 0d);
    }

    public void Save(Currency currency)
    {
        // 1단계: 잔액을 문화권과 상관없는 문자열로 바꿔 저장한다.
        PlayerPrefs.SetString(MakeKey(currency.Type), currency.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 2단계: 디스크에 기록한다.
        PlayerPrefs.Save();
    }

    // 계정과 재화 종류마다 따로 쓰는 키를 만든다. 예: {이메일}_Currency_Gold
    private string MakeKey(CurrencyType type)
    {
        return _email + "_" + KeyPrefix + type;
    }
}
