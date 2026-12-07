using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 종류별 재화 잔액을 들고 늘리고 줄이는 재화 매니저
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private const string LoginSceneName = "LoginScene";

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    private ICurrencyRepository _repository;

    // 재화가 바뀌면 바뀐 뒤의 잔액을 담아 구독자에게 알린다
    public event Action<Currency> OnCurrencyChanged;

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
        _repository = new PlayerPrefsCurrencyRepository(email);

        // 저장된 잔액을 불러온다
        LoadBalances();
    }

    private void LoadBalances()
    {
        // 재화 종류마다 저장소에서 잔액을 읽어 배열을 채운다
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public Currency Get(CurrencyType type)
    {
        // 종류의 잔액을 돌려준다
        return _balances[(int)type];
    }

    public void Add(Currency amount)
    {
        // 0은 받지 않는다
        if (amount.IsZero)
        {
            return;
        }

        // 해당 종류의 잔액에 더한다
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 종류의 잔액만 저장한다
        _repository.Save(_balances[index]);

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke(_balances[index]);
    }

    public bool TrySpend(Currency amount)
    {
        // 잔액이 모자라면 쓰지 않는다
        int index = (int)amount.Type;
        if (_balances[index] < amount)
        {
            return false;
        }

        // 해당 종류의 잔액에서 뺀다
        _balances[index] -= amount;

        // 바뀐 종류의 잔액만 저장한다
        _repository.Save(_balances[index]);

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke(_balances[index]);
        return true;
    }
}
