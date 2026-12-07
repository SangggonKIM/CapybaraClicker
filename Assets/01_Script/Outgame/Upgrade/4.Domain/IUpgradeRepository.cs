// 업그레이드 레벨을 불러오고 저장하는 저장소의 약속이다.
public interface IUpgradeRepository
{
    // 업그레이드 종류의 레벨을 돌려준다. 저장된 값이 없거나 읽을 수 없으면 0을 돌려준다.
    int LoadLevel(UpgradeType type);

    // 업그레이드 종류의 레벨을 저장한다.
    void SaveLevel(UpgradeType type, int level);
}
