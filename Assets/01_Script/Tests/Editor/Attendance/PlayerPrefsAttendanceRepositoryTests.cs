using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

// 출석 저장소가 계정별 키로 칸 수와 날짜를 저장·복원하고, 깨진 값은 0칸으로 읽는지 확인하는 테스트.
public class PlayerPrefsAttendanceRepositoryTests
{
    private const string EmailA = "test_attendance_A@example.com";
    private const string EmailB = "test_attendance_B@example.com";
    private const string PrefixEmail = "a@x.com";
    private const string PrefixEmailLonger = "ba@x.com";

    private static readonly DateTime Today = new DateTime(2026, 12, 8);
    private static readonly string[] Emails = { EmailA, EmailB, PrefixEmail, PrefixEmailLonger };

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

    private static void DeleteKeys()
    {
        foreach (string email in Emails)
        {
            PlayerPrefs.DeleteKey(CountKey(email));
            PlayerPrefs.DeleteKey(DateKey(email));
        }
    }

    private static string CountKey(string email)
    {
        return email + "_Attendance_ClaimedCount";
    }

    private static string DateKey(string email)
    {
        return email + "_Attendance_LastClaimDate";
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

    private static void AssertEmpty(AttendanceRecord record)
    {
        Assert.That(record.ClaimedCount, Is.EqualTo(0));
        Assert.That(record.LastClaimDate, Is.Null);
    }

    private static void AssertRecord(AttendanceRecord record, int count, DateTime date)
    {
        Assert.That(record.ClaimedCount, Is.EqualTo(count));
        Assert.That(record.LastClaimDate, Is.EqualTo(date));
    }

    // ---------- 정상 ----------

    [Test]
    public void 이메일_A로_저장하고_같은_이메일의_새_저장소로_불러오면_같은_값이다()
    {
        // 준비: 이메일 A로 3칸·오늘을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new AttendanceRecord(3, Today));

        // 실행: 같은 이메일의 새 저장소로 불러온다.
        AttendanceRecord loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 3칸·2026-12-08
        AssertRecord(loaded, 3, Today);
    }

    [Test]
    public void 저장하면_칸_수_키에_칸_수가_있다()
    {
        // 준비·실행: 3칸을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new AttendanceRecord(3, Today));

        // 확인: 칸 수 키에 "3"
        Assert.That(PlayerPrefs.GetString(CountKey(EmailA), string.Empty), Is.EqualTo("3"));
    }

    [Test]
    public void 저장하면_날짜_키에_yyyy_MM_dd_날짜가_있다()
    {
        // 준비·실행: 3칸·2026-12-08을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new AttendanceRecord(3, Today));

        // 확인: 날짜 키에 "2026-12-08"
        Assert.That(PlayerPrefs.GetString(DateKey(EmailA), string.Empty), Is.EqualTo("2026-12-08"));
    }

    [Test]
    public void 시각이_붙은_날짜를_저장하면_날짜_키에는_날짜만_있다()
    {
        // 준비: 2026-12-08 23:59로 만든 값
        var record = new AttendanceRecord(3, new DateTime(2026, 12, 8, 23, 59, 0));

        // 실행: 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(record);

        // 확인: 날짜 키에는 "2026-12-08"만 있다.
        Assert.That(PlayerPrefs.GetString(DateKey(EmailA), string.Empty), Is.EqualTo("2026-12-08"));
    }

    [Test]
    public void 다시_저장하면_새_값으로_덮어쓴다()
    {
        // 준비: 3칸을 저장한 저장소
        var repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new AttendanceRecord(3, Today));

        // 실행: 4칸·2026-12-09를 다시 저장하고 불러온다.
        repository.Save(new AttendanceRecord(4, Today.AddDays(1)));
        AttendanceRecord loaded = repository.Load();

        // 확인: 4칸·2026-12-09
        AssertRecord(loaded, 4, Today.AddDays(1));
    }

    [Test]
    public void 이메일_A로_저장하고_이메일_B로_불러오면_0칸이다()
    {
        // 준비: 이메일 A로 3칸을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new AttendanceRecord(3, Today));

        // 실행: 이메일 B의 저장소로 불러온다.
        AttendanceRecord loaded = new PlayerPrefsAttendanceRepository(EmailB).Load();

        // 확인: 0칸·날짜 없음
        AssertEmpty(loaded);
    }

    [Test]
    public void 문화권이_ar_SA여도_저장하고_불러오면_같은_날짜가_나온다()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            // 준비: 문화권을 ar-SA로 바꾼다.
            CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
            var repository = new PlayerPrefsAttendanceRepository(EmailA);

            // 실행: 저장하고 불러온다.
            repository.Save(new AttendanceRecord(3, Today));
            AttendanceRecord loaded = repository.Load();

            // 확인: 같은 날짜 2026-12-08
            AssertRecord(loaded, 3, Today);
        }
        finally
        {
            // 문화권을 되돌린다.
            CultureInfo.CurrentCulture = original;
        }
    }

    [Test]
    public void 문화권이_ar_SA여도_저장하면_날짜_키에_yyyy_MM_dd_날짜가_있다()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            // 준비: 문화권을 ar-SA로 바꾼다.
            CultureInfo.CurrentCulture = new CultureInfo("ar-SA");

            // 실행: 저장한다.
            new PlayerPrefsAttendanceRepository(EmailA).Save(new AttendanceRecord(3, Today));

            // 확인: 날짜 키에 "2026-12-08"
            Assert.That(PlayerPrefs.GetString(DateKey(EmailA), string.Empty), Is.EqualTo("2026-12-08"));
        }
        finally
        {
            // 문화권을 되돌린다.
            CultureInfo.CurrentCulture = original;
        }
    }

    // ---------- 경계 ----------

    [Test]
    public void 저장된_값이_없으면_예외_없이_0칸이다()
    {
        // 준비: 두 키 모두 없다.
        var repository = new PlayerPrefsAttendanceRepository(EmailA);
        AttendanceRecord loaded = default;

        // 실행: 불러온다.
        Assert.DoesNotThrow(() => loaded = repository.Load());

        // 확인: 0칸·날짜 없음
        AssertEmpty(loaded);
    }

    [Test]
    public void 칸_수_0이고_날짜가_없으면_0칸이다()
    {
        // 준비: 칸 수 "0", 날짜 없음
        SetRaw(EmailA, "0", null);

        // 실행·확인: 0칸·날짜 없음
        AssertEmpty(new PlayerPrefsAttendanceRepository(EmailA).Load());
    }

    [Test]
    public void 칸_수_7이고_날짜가_있으면_7칸이다()
    {
        // 준비: 칸 수 "7", 날짜 "2026-12-08"
        SetRaw(EmailA, "7", "2026-12-08");

        // 실행·확인: 7칸·2026-12-08
        AssertRecord(new PlayerPrefsAttendanceRepository(EmailA).Load(), 7, Today);
    }

    [Test]
    public void 칸_수_1이고_날짜가_있으면_1칸이다()
    {
        // 준비: 칸 수 "1", 날짜 "2026-12-08"
        SetRaw(EmailA, "1", "2026-12-08");

        // 실행·확인: 1칸·2026-12-08
        AssertRecord(new PlayerPrefsAttendanceRepository(EmailA).Load(), 1, Today);
    }

    [Test]
    public void 칸_수가_8이면_0칸이다()
    {
        // 준비: 칸 수 "8", 날짜 "2026-12-08"
        SetRaw(EmailA, "8", "2026-12-08");

        // 실행·확인: 0칸·날짜 없음
        AssertEmpty(new PlayerPrefsAttendanceRepository(EmailA).Load());
    }

    [Test]
    public void 칸_수가_음수_1이면_0칸이다()
    {
        // 준비: 칸 수 "-1", 날짜 "2026-12-08"
        SetRaw(EmailA, "-1", "2026-12-08");

        // 실행·확인: 0칸·날짜 없음
        AssertEmpty(new PlayerPrefsAttendanceRepository(EmailA).Load());
    }

    [Test]
    public void 칸_수_3인데_날짜가_없거나_비어_있으면_0칸이다()
    {
        // 준비: 칸 수 "3", 날짜 키 없음
        SetRaw(EmailA, "3", null);

        // 실행·확인: 0칸·날짜 없음
        AssertEmpty(new PlayerPrefsAttendanceRepository(EmailA).Load());

        // 준비: 칸 수 "3", 날짜 빈 문자열
        SetRaw(EmailA, "3", string.Empty);

        // 실행·확인: 0칸·날짜 없음
        AssertEmpty(new PlayerPrefsAttendanceRepository(EmailA).Load());
    }

    [Test]
    public void 칸_수_키가_없는데_날짜가_있으면_0칸이다()
    {
        // 준비: 칸 수 키 없음, 날짜 "2026-12-08"
        SetRaw(EmailA, null, "2026-12-08");

        // 실행·확인: 0칸·날짜 없음
        AssertEmpty(new PlayerPrefsAttendanceRepository(EmailA).Load());
    }

    [Test]
    public void 칸_수_0인데_날짜가_있으면_0칸이다()
    {
        // 준비: 칸 수 "0", 날짜 "2026-12-08"
        SetRaw(EmailA, "0", "2026-12-08");

        // 실행·확인: 0칸·날짜 없음
        AssertEmpty(new PlayerPrefsAttendanceRepository(EmailA).Load());
    }

    [Test]
    public void 다른_이메일_접두사는_서로_섞이지_않는다()
    {
        // 준비: a@x.com과 ba@x.com에 서로 다른 값을 저장한다.
        new PlayerPrefsAttendanceRepository(PrefixEmail).Save(new AttendanceRecord(2, Today));
        new PlayerPrefsAttendanceRepository(PrefixEmailLonger).Save(new AttendanceRecord(5, Today.AddDays(1)));

        // 실행: 각각 불러온다.
        AttendanceRecord first = new PlayerPrefsAttendanceRepository(PrefixEmail).Load();
        AttendanceRecord second = new PlayerPrefsAttendanceRepository(PrefixEmailLonger).Load();

        // 확인: 각자의 값이다.
        AssertRecord(first, 2, Today);
        AssertRecord(second, 5, Today.AddDays(1));
    }

    // ---------- 예외 ----------

    [Test]
    public void 이메일이_null이면_ArgumentException이_난다()
    {
        // 실행·확인: null 이메일은 거부한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(null));
    }

    [Test]
    public void 이메일이_빈_문자열이면_ArgumentException이_난다()
    {
        // 실행·확인: 빈 이메일은 거부한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(string.Empty));
    }

    [Test]
    public void 이메일이_공백뿐이면_ArgumentException이_난다()
    {
        // 실행·확인: 공백뿐인 이메일은 거부한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository("   "));
    }

    [Test]
    public void 칸_수가_숫자가_아니면_예외_없이_0칸이다()
    {
        // 준비: 칸 수 "abc", 날짜 "2026-12-08"
        SetRaw(EmailA, "abc", "2026-12-08");
        var repository = new PlayerPrefsAttendanceRepository(EmailA);
        AttendanceRecord loaded = default;

        // 실행: 불러온다.
        Assert.DoesNotThrow(() => loaded = repository.Load());

        // 확인: 0칸·날짜 없음
        AssertEmpty(loaded);
    }

    [Test]
    public void 칸_수가_소수면_예외_없이_0칸이다()
    {
        // 준비: 칸 수 "3.5", 날짜 "2026-12-08"
        SetRaw(EmailA, "3.5", "2026-12-08");
        var repository = new PlayerPrefsAttendanceRepository(EmailA);
        AttendanceRecord loaded = default;

        // 실행: 불러온다.
        Assert.DoesNotThrow(() => loaded = repository.Load());

        // 확인: 0칸·날짜 없음
        AssertEmpty(loaded);
    }

    [Test]
    public void 날짜_형식이_yyyy_MM_dd가_아니면_예외_없이_0칸이다()
    {
        foreach (string badDate in new[] { "not-a-date", "2026/12/08" })
        {
            // 준비: 칸 수 "3", 형식이 틀린 날짜
            SetRaw(EmailA, "3", badDate);
            var repository = new PlayerPrefsAttendanceRepository(EmailA);
            AttendanceRecord loaded = default;

            // 실행: 불러온다.
            Assert.DoesNotThrow(() => loaded = repository.Load(), badDate);

            // 확인: 0칸·날짜 없음
            AssertEmpty(loaded);
        }
    }

    [Test]
    public void 없는_날짜면_예외_없이_0칸이다()
    {
        // 준비: 칸 수 "3", 날짜 "2026-13-45"
        SetRaw(EmailA, "3", "2026-13-45");
        var repository = new PlayerPrefsAttendanceRepository(EmailA);
        AttendanceRecord loaded = default;

        // 실행: 불러온다.
        Assert.DoesNotThrow(() => loaded = repository.Load());

        // 확인: 0칸·날짜 없음
        AssertEmpty(loaded);
    }
}
