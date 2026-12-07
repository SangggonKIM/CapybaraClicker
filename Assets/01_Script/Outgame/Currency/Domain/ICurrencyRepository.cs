// 재화 잔액을 불러오고 저장하는 저장소의 약속이다.
public interface ICurrencyRepository
{
    // 재화 종류의 잔액을 돌려준다.
    double Load(CurrencyType type);

    // 재화 종류의 잔액을 저장한다.
    void Save(CurrencyType type, double amount);
}
