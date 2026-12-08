using System;
using NUnit.Framework;

// 출석 기록이 받을 수 있는지 판단하고, 받은 뒤의 새 값을 만들고, 잘못된 값을 거부하는지 확인하는 테스트.
public class AttendanceRecordTests
{
    // 테스트의 오늘 날짜
    private static readonly DateTime Today = new DateTime(2026, 12, 8);

    [Test]
    public void 칸_0이고_날짜가_없으면_받을_수_있다()
    {
        // 준비: 0칸, 날짜 없음
        var record = new AttendanceRecord(0, null);

        // 실행·확인: 받을 수 있어야 한다.
        Assert.That(record.CanClaim(Today), Is.True);
    }

    [Test]
    public void 칸_0이면_다음_칸은_1일차다()
    {
        // 준비: 0칸, 날짜 없음
        var record = new AttendanceRecord(0, null);

        // 실행·확인: 다음 일차는 1
        Assert.That(record.NextDay, Is.EqualTo(1));
    }

    [Test]
    public void 칸_0에_오늘로_받으면_칸_1_마지막_날짜_오늘인_새_값이_나온다()
    {
        // 준비: 0칸, 날짜 없음
        var record = new AttendanceRecord(0, null);

        // 실행: 오늘 받는다.
        AttendanceRecord claimed = record.Claim(Today);

        // 확인: 칸 수 1, 마지막 날짜 오늘
        Assert.That(claimed.ClaimedCount, Is.EqualTo(1));
        Assert.That(claimed.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 칸_0에_받은_뒤에도_원래_값은_0칸_날짜_없음_그대로다()
    {
        // 준비: 0칸, 날짜 없음
        var record = new AttendanceRecord(0, null);

        // 실행: 받는다.
        record.Claim(Today);

        // 확인: 원래 값은 그대로
        Assert.That(record.ClaimedCount, Is.EqualTo(0));
        Assert.That(record.LastClaimDate, Is.Null);
    }

    [Test]
    public void 마지막_날짜가_오늘이면_받을_수_없다()
    {
        // 준비: 1칸, 오늘 받음
        var record = new AttendanceRecord(1, Today);

        // 실행·확인: 받을 수 없어야 한다.
        Assert.That(record.CanClaim(Today), Is.False);
    }

    [Test]
    public void 칸_3_마지막_날짜_5일_전이면_오늘_받아_칸_4가_된다()
    {
        // 준비: 3칸, 5일 전
        var record = new AttendanceRecord(3, new DateTime(2026, 12, 3));

        // 실행: 오늘 받는다.
        AttendanceRecord claimed = record.Claim(Today);

        // 확인: 칸 수 4, 마지막 날짜 오늘
        Assert.That(claimed.ClaimedCount, Is.EqualTo(4));
        Assert.That(claimed.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 칸_3이면_다음_칸은_4일차다()
    {
        // 준비: 3칸
        var record = new AttendanceRecord(3, new DateTime(2026, 12, 3));

        // 실행·확인: 다음 일차는 4
        Assert.That(record.NextDay, Is.EqualTo(4));
    }

    [Test]
    public void 어제_2359에_받고_오늘_0001에_물으면_받을_수_있다()
    {
        // 준비: 어제 23:59에 받음
        var record = new AttendanceRecord(1, new DateTime(2026, 12, 7, 23, 59, 0));

        // 실행·확인: 오늘 00:01에는 받을 수 있어야 한다.
        Assert.That(record.CanClaim(new DateTime(2026, 12, 8, 0, 1, 0)), Is.True);
    }

    [Test]
    public void 칸_3_날짜_오늘을_넣으면_그대로_들고_있다()
    {
        // 준비·실행: 3칸, 오늘 날짜로 만든다.
        var record = new AttendanceRecord(3, Today);

        // 확인: 넣은 값 그대로
        Assert.That(record.ClaimedCount, Is.EqualTo(3));
        Assert.That(record.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 마지막_날짜가_어제이면_받을_수_있다()
    {
        // 준비: 어제 받음
        var record = new AttendanceRecord(1, new DateTime(2026, 12, 7));

        // 실행·확인: 받을 수 있어야 한다.
        Assert.That(record.CanClaim(Today), Is.True);
    }

    [Test]
    public void 마지막_날짜와_오늘이_같은_날이면_시각이_달라도_받을_수_없다()
    {
        // 준비: 오늘 00:00에 받음
        var record = new AttendanceRecord(1, new DateTime(2026, 12, 8, 0, 0, 0));

        // 실행·확인: 오늘 23:59에도 받을 수 없어야 한다.
        Assert.That(record.CanClaim(new DateTime(2026, 12, 8, 23, 59, 0)), Is.False);
    }

    [Test]
    public void 마지막_날짜가_내일이면_받을_수_없다()
    {
        // 준비: 내일 날짜(시계 역행)
        var record = new AttendanceRecord(1, new DateTime(2026, 12, 9));

        // 실행·확인: 받을 수 없어야 한다.
        Assert.That(record.CanClaim(Today), Is.False);
    }

    [Test]
    public void 오늘이_1530이면_마지막_날짜는_같은_날_0000이_된다()
    {
        // 준비: 0칸, 날짜 없음
        var record = new AttendanceRecord(0, null);

        // 실행: 오후 3시 30분에 받는다.
        AttendanceRecord claimed = record.Claim(new DateTime(2026, 12, 8, 15, 30, 0));

        // 확인: 날짜만 남는다.
        Assert.That(claimed.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 8, 0, 0, 0)));
    }

    [Test]
    public void 칸_0_날짜_없음이면_예외_없이_만들어진다()
    {
        // 실행·확인: 예외가 없어야 한다.
        Assert.DoesNotThrow(() => new AttendanceRecord(0, null));
    }

    [Test]
    public void 칸_7_날짜_있음이면_예외_없이_만들어진다()
    {
        // 실행·확인: 예외가 없어야 한다.
        Assert.DoesNotThrow(() => new AttendanceRecord(7, Today));
    }

    [Test]
    public void 칸_수_음수_1이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 범위 밖 예외
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceRecord(-1, Today));
    }

    [Test]
    public void 칸_수_8이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 범위 밖 예외
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceRecord(8, Today));
    }

    [Test]
    public void default_값은_칸_0이고_받을_수_있다()
    {
        // 준비: 기본값
        AttendanceRecord record = default;

        // 실행·확인: 0칸이고 받을 수 있어야 한다.
        Assert.That(record.ClaimedCount, Is.EqualTo(0));
        Assert.That(record.CanClaim(Today), Is.True);
    }

    [Test]
    public void 칸_0인데_날짜가_있으면_ArgumentException이_난다()
    {
        // 실행·확인: 짝이 안 맞는 예외
        Assert.Throws<ArgumentException>(() => new AttendanceRecord(0, Today));
    }

    [Test]
    public void 칸_1인데_날짜가_없으면_ArgumentException이_난다()
    {
        // 실행·확인: 짝이 안 맞는 예외
        Assert.Throws<ArgumentException>(() => new AttendanceRecord(1, null));
    }

    [Test]
    public void 칸_7인데_날짜가_없으면_ArgumentException이_난다()
    {
        // 실행·확인: 짝이 안 맞는 예외
        Assert.Throws<ArgumentException>(() => new AttendanceRecord(7, null));
    }

    [Test]
    public void Claim은_마지막_날짜가_오늘이면_InvalidOperationException이_난다()
    {
        // 준비: 오늘 받음
        var record = new AttendanceRecord(1, Today);

        // 실행·확인: 받을 수 없어 예외
        Assert.Throws<InvalidOperationException>(() => record.Claim(Today));
    }

    [Test]
    public void Claim은_마지막_날짜가_내일이면_InvalidOperationException이_난다()
    {
        // 준비: 내일 날짜(시계 역행)
        var record = new AttendanceRecord(1, new DateTime(2026, 12, 9));

        // 실행·확인: 받을 수 없어 예외
        Assert.Throws<InvalidOperationException>(() => record.Claim(Today));
    }
}
