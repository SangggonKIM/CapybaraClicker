using System;

// 종류별 재화 잔액을 들고 늘리고 줄이는 재화 매니저
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];
    private ICurrencyRepository _repository;

    // 재화가 바뀌면 바뀐 종류를 담아 구독자에게 알린다
    public event Action<CurrencyType> OnCurrencyChanged;

    protected override void Awake()
    {
        // 싱글톤 초기화를 먼저 한다
        base.Awake();

        // 저장소를 만들어 넣는다
        _repository = new PlayerPrefsCurrencyRepository();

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

    public double Get(CurrencyType type)
    {
        // 종류의 잔액을 돌려준다
        return _balances[(int)type];
    }

    public void Add(CurrencyType type, double amount)
    {
        // 0 이하는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 해당 종류의 잔액을 더한다
        _balances[(int)type] += amount;

        // 바뀐 종류의 잔액만 저장한다
        _repository.Save(type, _balances[(int)type]);

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke(type);
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        // 음수이거나 잔액이 모자라면 쓰지 않는다
        if (amount < 0 || _balances[(int)type] < amount)
        {
            return false;
        }

        // 해당 종류의 잔액을 뺀다
        _balances[(int)type] -= amount;

        // 바뀐 종류의 잔액만 저장한다
        _repository.Save(type, _balances[(int)type]);

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke(type);
        return true;
    }
}
