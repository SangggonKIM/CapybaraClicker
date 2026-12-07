using System;
using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 정수로 저장하는 저장소다. 키 앞에 이메일을 붙여 계정마다 따로 저장한다.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 비어 있으면 계정을 구별할 수 없으니 만들 수 없다.
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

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

    // 계정과 업그레이드 종류마다 따로 쓰는 키를 만든다. 예: {이메일}_Upgrade_ClickFlat
    private string MakeKey(UpgradeType type)
    {
        return _email + "_" + KeyPrefix + type;
    }
}
