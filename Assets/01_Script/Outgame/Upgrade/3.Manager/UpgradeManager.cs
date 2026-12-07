using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 종류별 업그레이드를 들고 레벨을 올리는 업그레이드 매니저. 재화를 쓰는 구매는 하지 않는다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();
    private IUpgradeRepository _repository;

    // 레벨이 오르면 올라간 업그레이드를 담아 구독자에게 알린다
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 클릭 파워. 저장하지 않고 읽을 때마다 계산한다 (귤 간식, 온천 힐링, 황금 카피바라)
    public double ClickPower =>
        (1 + _upgrades[UpgradeType.ClickFlat].Effect)
        * (1 + _upgrades[UpgradeType.ClickPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    // 자동 파워. 저장하지 않고 읽을 때마다 계산한다 (오리 친구, 카피바라 모자, 황금 카피바라)
    public double AutoPower =>
        (1 + _upgrades[UpgradeType.AutoFlat].Effect)
        * (1 + _upgrades[UpgradeType.AutoPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    protected override void Awake()
    {
        // 싱글톤 초기화를 먼저 한다
        base.Awake();

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬으로 돌아간다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 이메일로 저장소를 만들어 넣는다
        _repository = new PlayerPrefsUpgradeRepository(email);

        // 테이블의 줄마다 저장된 레벨로 업그레이드를 만든다
        CreateUpgrades();
    }

    private void CreateUpgrades()
    {
        // 1단계: 테이블이 연결되어 있는지 확인한다
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeManager에 UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        // 2단계: 줄마다 저장된 레벨로 업그레이드를 만들고, 겹치는 종류를 모은다
        List<UpgradeType> duplicated = new List<UpgradeType>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            // 저장된 레벨이 최대 레벨보다 크면 최대 레벨로 맞춘다
            int level = Math.Min(_repository.LoadLevel(spec.Type), spec.MaxLevel);
            Upgrade upgrade = new Upgrade(spec, level);
            if (!_upgrades.TryAdd(upgrade.Type, upgrade))
            {
                duplicated.Add(upgrade.Type);
            }
        }

        // 3단계: 빠진 종류를 모은다
        List<UpgradeType> missing = new List<UpgradeType>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            if (!_upgrades.ContainsKey(type))
            {
                missing.Add(type);
            }
        }

        // 4단계: 다섯 종류가 한 번씩이 아니면 무엇이 빠졌거나 겹쳤는지 적어 예외를 던진다
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"UpgradeSpecTableSO는 업그레이드 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }
    }

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 종류의 업그레이드를 돌려준다
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 레벨을 올릴 수 없으면(최대 레벨) 알리지 않고 끝낸다
        Upgrade upgrade = _upgrades[type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 종류의 레벨만 저장한다
        _repository.SaveLevel(type, upgrade.Level);

        // 레벨이 올랐다고 알린다
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
