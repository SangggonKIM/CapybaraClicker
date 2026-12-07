// 재화 잔액을 불러오고 저장하는 저장소의 약속이다.
public interface ICurrencyRepository
{
    // 재화 종류의 잔액을 돌려준다. 만들 수 없는 값이면 그 종류의 0을 돌려준다.
    Currency Load(CurrencyType type);

    // 재화 하나의 잔액을 저장한다.
    void Save(Currency currency);
}
