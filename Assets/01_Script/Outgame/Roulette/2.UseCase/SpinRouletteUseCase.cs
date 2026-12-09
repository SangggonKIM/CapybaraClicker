// 다시 확인, 당첨 칸 뽑기, 룰렛 기록, 재화 지급의 순서를 맡는 유스케이스
public class SpinRouletteUseCase
{
    // 지금 돌릴 수 있는지 매니저에 묻는다
    public bool CanExecute()
    {
        return RouletteManager.Instance.CanSpin;
    }

    // 재확인 → 칸 뽑기 → TrySpin → CurrencyManager.Add. 불가능하면 아무것도 바꾸지 않고 false
    public bool Execute(out int slotIndex)
    {
        slotIndex = -1;

        // 1단계: 돌릴 수 없으면 아무것도 바꾸지 않는다 (오늘 날짜로 다시 계산)
        if (!CanExecute())
        {
            return false;
        }

        // 2단계: 가중치 합 안에서 랜덤 값을 만들어 당첨 칸을 뽑는다
        RouletteManager roulette = RouletteManager.Instance;
        int roll = UnityEngine.Random.Range(0, roulette.Table.TotalWeight);
        int pickedIndex = roulette.Table.PickIndex(roll);
        Currency reward = roulette.GetSlot(pickedIndex).ToCurrency();

        // 3단계: 룰렛 기록을 먼저 바꾼다 (중간에 꺼지면 유저에게 이득이 되는 지급을 나중에 한다)
        if (!roulette.TrySpin())
        {
            return false;
        }

        // 4단계: 당첨 칸의 재화를 지급한다
        CurrencyManager.Instance.Add(reward);

        // 5단계: 화면이 이 칸에 휠을 멈추도록 칸 번호를 돌려준다
        slotIndex = pickedIndex;
        return true;
    }
}
