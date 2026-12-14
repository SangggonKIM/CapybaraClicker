using System.Collections.Generic;
using NUnit.Framework;

// 서버 출석 보상 표 DTO가 Currency 7칸으로 바뀔 때 정해 둔 규칙을 지키는지 확인하는 테스트.
public class AttendanceRewardTableDTOTests
{
    [Test]
    public void 올바른_7칸이면_일차_순서의_Currency를_돌려준다()
    {
        // 준비: 1~7일차를 모두 채운 표를 만든다.
        AttendanceRewardTableDTO table = CreateTable(
            Reward(1, "Gold", 100), Reward(2, "Gold", 100), Reward(3, "Gem", 5), Reward(4, "Gold", 100),
            Reward(5, "Gold", 100), Reward(6, "Gem", 5), Reward(7, "Gem", 5));

        // 실행: Currency로 바꾼다.
        bool ok = table.TryToCurrencies(out Currency[] currencies, out string error);

        // 확인: 성공하고 일차 순서대로 값이 들어 있어야 한다.
        Assert.That(ok, Is.True);
        Assert.That(error, Is.Null);
        Assert.That(currencies[0], Is.EqualTo(new Currency(CurrencyType.Gold, 100d)));
        Assert.That(currencies[2], Is.EqualTo(new Currency(CurrencyType.Gem, 5d)));
        Assert.That(currencies[6], Is.EqualTo(new Currency(CurrencyType.Gem, 5d)));
    }

    [Test]
    public void 일차가_뒤섞여_와도_일차_자리에_맞게_담는다()
    {
        // 준비: 7일차부터 거꾸로 온 표를 만든다.
        AttendanceRewardTableDTO table = CreateTable(
            Reward(7, "Gem", 7), Reward(6, "Gold", 6), Reward(5, "Gold", 5), Reward(4, "Gold", 4),
            Reward(3, "Gold", 3), Reward(2, "Gold", 2), Reward(1, "Gold", 1));

        // 실행: Currency로 바꾼다.
        bool ok = table.TryToCurrencies(out Currency[] currencies, out string error);

        // 확인: 1일차가 첫 칸, 7일차가 마지막 칸이어야 한다.
        Assert.That(ok, Is.True);
        Assert.That(currencies[0].Amount, Is.EqualTo(1d));
        Assert.That(currencies[6].Amount, Is.EqualTo(7d));
    }

    [Test]
    public void 목록이_null이면_false를_돌려준다()
    {
        // 준비: 목록이 없는 표를 만든다.
        AttendanceRewardTableDTO table = new AttendanceRewardTableDTO();

        // 실행·확인: 실패하고 이유가 있어야 한다.
        Assert.That(table.TryToCurrencies(out Currency[] currencies, out string error), Is.False);
        Assert.That(currencies, Is.Null);
        Assert.That(error, Is.Not.Empty);
    }

    [Test]
    public void 칸이_6개면_false를_돌려준다()
    {
        // 준비: 6칸짜리 표를 만든다.
        AttendanceRewardTableDTO table = CreateTable(
            Reward(1, "Gold", 1), Reward(2, "Gold", 1), Reward(3, "Gold", 1),
            Reward(4, "Gold", 1), Reward(5, "Gold", 1), Reward(6, "Gold", 1));

        // 실행·확인: 실패해야 한다.
        Assert.That(table.TryToCurrencies(out _, out string error), Is.False);
        Assert.That(error, Does.Contain("6"));
    }

    [Test]
    public void 칸이_8개면_false를_돌려준다()
    {
        // 준비: 8칸짜리 표를 만든다.
        AttendanceRewardTableDTO table = CreateTable(
            Reward(1, "Gold", 1), Reward(2, "Gold", 1), Reward(3, "Gold", 1), Reward(4, "Gold", 1),
            Reward(5, "Gold", 1), Reward(6, "Gold", 1), Reward(7, "Gold", 1), Reward(8, "Gold", 1));

        // 실행·확인: 실패해야 한다.
        Assert.That(table.TryToCurrencies(out _, out _), Is.False);
    }

    [Test]
    public void 일차가_중복되면_false를_돌려준다()
    {
        // 준비: 1일차가 두 번 나오는 7칸 표를 만든다.
        AttendanceRewardTableDTO table = CreateTable(
            Reward(1, "Gold", 1), Reward(1, "Gold", 1), Reward(3, "Gold", 1), Reward(4, "Gold", 1),
            Reward(5, "Gold", 1), Reward(6, "Gold", 1), Reward(7, "Gold", 1));

        // 실행·확인: 실패해야 한다.
        Assert.That(table.TryToCurrencies(out _, out _), Is.False);
    }

    [Test]
    public void 일차가_범위_밖이면_false를_돌려준다()
    {
        // 준비: 0일차가 들어 있는 7칸 표를 만든다.
        AttendanceRewardTableDTO table = CreateTable(
            Reward(0, "Gold", 1), Reward(2, "Gold", 1), Reward(3, "Gold", 1), Reward(4, "Gold", 1),
            Reward(5, "Gold", 1), Reward(6, "Gold", 1), Reward(7, "Gold", 1));

        // 실행·확인: 실패해야 한다.
        Assert.That(table.TryToCurrencies(out _, out _), Is.False);
    }

    [Test]
    public void 알_수_없는_재화_종류면_false를_돌려준다()
    {
        // 준비: 종류가 Diamond인 칸이 있는 표를 만든다.
        AttendanceRewardTableDTO table = CreateValidTableWith(Reward(3, "Diamond", 5));

        // 실행·확인: 실패해야 한다.
        Assert.That(table.TryToCurrencies(out _, out _), Is.False);
    }

    [Test]
    public void 종류가_Count면_false를_돌려준다()
    {
        // 준비: 종류가 Count인 칸이 있는 표를 만든다.
        AttendanceRewardTableDTO table = CreateValidTableWith(Reward(3, "Count", 5));

        // 실행·확인: 실패해야 한다.
        Assert.That(table.TryToCurrencies(out _, out _), Is.False);
    }

    [Test]
    public void 종류가_숫자_문자열이면_false를_돌려준다()
    {
        // 준비: 종류가 정의되지 않은 숫자 "99"인 칸이 있는 표를 만든다.
        AttendanceRewardTableDTO table = CreateValidTableWith(Reward(3, "99", 5));

        // 실행·확인: 실패해야 한다.
        Assert.That(table.TryToCurrencies(out _, out _), Is.False);
    }

    [Test]
    public void 금액이_음수면_false를_돌려준다()
    {
        // 준비: 금액이 -1인 칸이 있는 표를 만든다.
        AttendanceRewardTableDTO table = CreateValidTableWith(Reward(3, "Gold", -1));

        // 실행·확인: 실패해야 한다.
        Assert.That(table.TryToCurrencies(out _, out _), Is.False);
    }

    // 지정한 칸들로 표를 만든다.
    private static AttendanceRewardTableDTO CreateTable(params AttendanceRewardDTO[] rewards)
    {
        return new AttendanceRewardTableDTO { data = new List<AttendanceRewardDTO>(rewards) };
    }

    // 모두 올바른 7칸 표에서 해당 일차 칸만 주어진 칸으로 바꾼다.
    private static AttendanceRewardTableDTO CreateValidTableWith(AttendanceRewardDTO replacement)
    {
        AttendanceRewardTableDTO table = CreateTable(
            Reward(1, "Gold", 1), Reward(2, "Gold", 1), Reward(3, "Gold", 1), Reward(4, "Gold", 1),
            Reward(5, "Gold", 1), Reward(6, "Gold", 1), Reward(7, "Gold", 1));
        table.data[replacement.day - 1] = replacement;
        return table;
    }

    private static AttendanceRewardDTO Reward(int day, string type, int amount)
    {
        return new AttendanceRewardDTO { day = day, type = type, amount = amount };
    }
}
