// 룰렛 기록을 불러오고 저장하는 저장소의 약속
public interface IRouletteRepository
{
    // 저장된 룰렛 기록을 돌려준다. 값이 없거나 깨져 있으면 0회·날짜 없음을 돌려준다
    RouletteRecord Load();

    // 룰렛 기록을 저장한다
    void Save(RouletteRecord record);
}
