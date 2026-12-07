using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하는 저장소다.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public double Load(CurrencyType type)
    {
        // 1단계: 재화 종류별 키로 저장된 문자열을 읽는다.
        string saved = PlayerPrefs.GetString(MakeKey(type), string.Empty);

        // 2단계: 숫자로 읽히면 그 값을, 아니면 0을 돌려준다.
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount))
        {
            return amount;
        }

        return 0;
    }

    public void Save(CurrencyType type, double amount)
    {
        // 1단계: 잔액을 문화권과 상관없는 문자열로 바꿔 저장한다.
        PlayerPrefs.SetString(MakeKey(type), amount.ToString("R", CultureInfo.InvariantCulture));

        // 2단계: 디스크에 기록한다.
        PlayerPrefs.Save();
    }

    // 재화 종류마다 따로 쓰는 키를 만든다.
    private static string MakeKey(CurrencyType type)
    {
        return KeyPrefix + type;
    }
}
