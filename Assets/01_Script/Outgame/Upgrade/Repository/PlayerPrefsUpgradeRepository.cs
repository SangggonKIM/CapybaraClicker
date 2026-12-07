using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 정수로 저장하는 저장소다.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public int LoadLevel(UpgradeType type)
    {
        // 1단계: 업그레이드 종류별 키로 저장된 레벨을 읽는다. 없으면 0이다.
        int level = PlayerPrefs.GetInt(MakeKey(type), 0);

        // 2단계: 음수 같은 값이면 0으로 돌려준다.
        return level < 0 ? 0 : level;
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 1단계: 레벨을 종류별 키로 저장한다.
        PlayerPrefs.SetInt(MakeKey(type), level);

        // 2단계: 디스크에 기록한다.
        PlayerPrefs.Save();
    }

    // 업그레이드 종류마다 따로 쓰는 키를 만든다.
    private static string MakeKey(UpgradeType type)
    {
        return KeyPrefix + type;
    }
}
