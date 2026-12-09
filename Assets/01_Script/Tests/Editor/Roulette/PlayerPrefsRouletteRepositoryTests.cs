using System;
using NUnit.Framework;
using UnityEngine;

// 룰렛 저장소가 계정별 키로 돌린 횟수와 날짜를 저장·복원하고, 깨진 값은 0회로 읽는지 확인하는 테스트.
public class PlayerPrefsRouletteRepositoryTests
{
    private const string EmailA = "test_roulette_A@example.com";
    private const string EmailB = "test_roulette_B@example.com";

    private static readonly DateTime Today = new DateTime(2026, 12, 9);
    private static readonly string[] Emails = { EmailA, EmailB };

    [SetUp]
    public void SetUp()
    {
        // 앞선 테스트가 남긴 키를 지운다.
        DeleteKeys();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트 전용 키를 지운다.
        DeleteKeys();
    }

    [Test]
    public void 저장한_적이_없으면_0회_날짜_없음이다()
    {
        // 실행: 처음 읽는다.
        RouletteRecord record = new PlayerPrefsRouletteRepository(EmailA).Load();

        // 확인: 0회, 날짜 없음
        AssertEmpty(record);
    }

    [Test]
    public void 돌린_횟수_2_날짜_오늘을_저장하면_새_저장소로_읽어도_같은_값이다()
    {
        // 준비: 2회, 오늘을 저장한다.
        new PlayerPrefsRouletteRepository(EmailA).Save(new RouletteRecord(2, Today));

        // 실행: 같은 이메일로 새 저장소를 만들어 읽는다.
        RouletteRecord loaded = new PlayerPrefsRouletteRepository(EmailA).Load();

        // 확인: 저장한 값 그대로
        Assert.That(loaded.SpinCount, Is.EqualTo(2));
        Assert.That(loaded.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 이메일_A로_3회를_저장해도_이메일_B는_0회_날짜_없음이다()
    {
        // 준비: A로 3회를 저장한다.
        new PlayerPrefsRouletteRepository(EmailA).Save(new RouletteRecord(3, Today));

        // 실행: B로 읽는다.
        RouletteRecord loaded = new PlayerPrefsRouletteRepository(EmailB).Load();

        // 확인: 계정마다 따로
        AssertEmpty(loaded);
    }

    [Test]
    public void 돌린_횟수_키가_숫자가_아니면_0회_날짜_없음이다()
    {
        // 준비: 횟수에 "abc"
        SetRaw(EmailA, "abc", "2026-12-09");

        // 실행·확인
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load());
    }

    [Test]
    public void 날짜_형식이_다르면_0회_날짜_없음이다()
    {
        // 준비: 날짜에 "2026/12/09"
        SetRaw(EmailA, "2", "2026/12/09");

        // 실행·확인
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load());
    }

    [Test]
    public void 돌린_횟수가_범위_밖이면_0회_날짜_없음이다()
    {
        // 준비: 횟수에 5
        SetRaw(EmailA, "5", "2026-12-09");

        // 실행·확인
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load());
    }

    [Test]
    public void 돌린_횟수_2인데_날짜_키가_없으면_0회_날짜_없음이다()
    {
        // 준비: 횟수만 있고 날짜 없음
        SetRaw(EmailA, "2", null);

        // 실행·확인
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load());
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void 이메일이_비어_있으면_저장소를_만들_수_없다(string email)
    {
        // 실행·확인: 예외
        Assert.Throws<ArgumentException>(() => new PlayerPrefsRouletteRepository(email));
    }

    private static void AssertEmpty(RouletteRecord record)
    {
        // 0회, 날짜 없음인지 확인한다.
        Assert.That(record.SpinCount, Is.EqualTo(0));
        Assert.That(record.LastSpinDate, Is.Null);
    }

    private static void DeleteKeys()
    {
        // 테스트 이메일의 두 키를 지운다.
        foreach (string email in Emails)
        {
            PlayerPrefs.DeleteKey(CountKey(email));
            PlayerPrefs.DeleteKey(DateKey(email));
        }
    }

    private static string CountKey(string email)
    {
        return email + "_Roulette_SpinCount";
    }

    private static string DateKey(string email)
    {
        return email + "_Roulette_LastSpinDate";
    }

    // 저장소를 거치지 않고 키에 값을 직접 쓴다. null이면 쓰지 않는다.
    private static void SetRaw(string email, string count, string date)
    {
        if (count != null)
        {
            PlayerPrefs.SetString(CountKey(email), count);
        }

        if (date != null)
        {
            PlayerPrefs.SetString(DateKey(email), date);
        }
    }
}
