using System;
using NUnit.Framework;

// 출석 기록이 칸 상태를 판단하고 7일 주기로 돌아가는지 확인하는 테스트.
public class AttendanceSlotStateTests
{
    // 테스트의 오늘 날짜
    private static readonly DateTime Today = new DateTime(2026, 12, 8);

    // 테스트의 어제 날짜
    private static readonly DateTime Yesterday = new DateTime(2026, 12, 7);

    [Test]
    public void 칸_2_마지막_날짜_어제이면_1일차는_받음이다()
    {
        // 준비: 2칸, 마지막 날짜 어제
        var record = new AttendanceRecord(2, Yesterday);

        // 실행·확인: 받음이어야 한다.
        Assert.That(record.GetSlotState(1, Today), Is.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 칸_2_마지막_날짜_어제이면_2일차는_받음이다()
    {
        // 준비: 2칸, 마지막 날짜 어제
        var record = new AttendanceRecord(2, Yesterday);

        // 실행·확인: 받음이어야 한다.
        Assert.That(record.GetSlotState(2, Today), Is.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 칸_2_마지막_날짜_어제이면_3일차는_오늘_받을_칸이다()
    {
        // 준비: 2칸, 마지막 날짜 어제
        var record = new AttendanceRecord(2, Yesterday);

        // 실행·확인: 오늘 받을 칸이어야 한다.
        Assert.That(record.GetSlotState(3, Today), Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 칸_2_마지막_날짜_어제이면_4일차와_7일차는_아직이다()
    {
        // 준비: 2칸, 마지막 날짜 어제
        var record = new AttendanceRecord(2, Yesterday);

        // 실행·확인: 아직이어야 한다.
        Assert.That(record.GetSlotState(4, Today), Is.EqualTo(AttendanceSlotState.Pending));
        Assert.That(record.GetSlotState(7, Today), Is.EqualTo(AttendanceSlotState.Pending));
    }

    [Test]
    public void 칸_2_마지막_날짜_오늘이면_1일차와_2일차는_받음이다()
    {
        // 준비: 2칸, 마지막 날짜 오늘
        var record = new AttendanceRecord(2, Today);

        // 실행·확인: 받음이어야 한다.
        Assert.That(record.GetSlotState(1, Today), Is.EqualTo(AttendanceSlotState.Claimed));
        Assert.That(record.GetSlotState(2, Today), Is.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 칸_2_마지막_날짜_오늘이면_3일차는_아직이다()
    {
        // 준비: 2칸, 마지막 날짜 오늘
        var record = new AttendanceRecord(2, Today);

        // 실행·확인: 오늘 받았으므로 다음 칸도 아직이어야 한다.
        Assert.That(record.GetSlotState(3, Today), Is.EqualTo(AttendanceSlotState.Pending));
    }

    [Test]
    public void 칸_2_마지막_날짜_오늘이면_4일차부터_7일차는_아직이다()
    {
        // 준비: 2칸, 마지막 날짜 오늘
        var record = new AttendanceRecord(2, Today);

        // 실행·확인: 아직이어야 한다.
        for (int day = 4; day <= 7; day++)
        {
            Assert.That(record.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Pending));
        }
    }

    [Test]
    public void 칸_0_날짜_없음이면_1일차는_오늘_받을_칸이다()
    {
        // 준비: 0칸, 날짜 없음
        var record = new AttendanceRecord(0, null);

        // 실행·확인: 오늘 받을 칸이어야 한다.
        Assert.That(record.GetSlotState(1, Today), Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 칸_0_날짜_없음이면_2일차와_7일차는_아직이다()
    {
        // 준비: 0칸, 날짜 없음
        var record = new AttendanceRecord(0, null);

        // 실행·확인: 아직이어야 한다.
        Assert.That(record.GetSlotState(2, Today), Is.EqualTo(AttendanceSlotState.Pending));
        Assert.That(record.GetSlotState(7, Today), Is.EqualTo(AttendanceSlotState.Pending));
    }

    [Test]
    public void 칸_6_마지막_날짜_어제에_오늘로_받으면_칸_7_마지막_날짜_오늘이다()
    {
        // 준비: 6칸, 마지막 날짜 어제
        var record = new AttendanceRecord(6, Yesterday);

        // 실행: 오늘 받는다.
        AttendanceRecord claimed = record.Claim(Today);

        // 확인: 칸 수 7, 마지막 날짜 오늘
        Assert.That(claimed.ClaimedCount, Is.EqualTo(7));
        Assert.That(claimed.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 칸_7_마지막_날짜_오늘이면_1일차와_7일차는_받음이다()
    {
        // 준비: 7칸, 마지막 날짜 오늘
        var record = new AttendanceRecord(7, Today);

        // 실행·확인: 받음이어야 한다.
        Assert.That(record.GetSlotState(1, Today), Is.EqualTo(AttendanceSlotState.Claimed));
        Assert.That(record.GetSlotState(7, Today), Is.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 칸_7_마지막_날짜_오늘이면_2일차부터_6일차도_받음이다()
    {
        // 준비: 7칸, 마지막 날짜 오늘
        var record = new AttendanceRecord(7, Today);

        // 실행·확인: 받음이어야 한다.
        for (int day = 2; day <= 6; day++)
        {
            Assert.That(record.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Claimed));
        }
    }

    [Test]
    public void 칸_7_마지막_날짜_어제이면_1일차는_오늘_받을_칸이다()
    {
        // 준비: 7칸, 마지막 날짜 어제
        var record = new AttendanceRecord(7, Yesterday);

        // 실행·확인: 새 주기의 1일차는 오늘 받을 칸이어야 한다.
        Assert.That(record.GetSlotState(1, Today), Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 칸_7_마지막_날짜_어제이면_2일차와_7일차는_아직이다()
    {
        // 준비: 7칸, 마지막 날짜 어제
        var record = new AttendanceRecord(7, Yesterday);

        // 실행·확인: 아직이어야 한다.
        Assert.That(record.GetSlotState(2, Today), Is.EqualTo(AttendanceSlotState.Pending));
        Assert.That(record.GetSlotState(7, Today), Is.EqualTo(AttendanceSlotState.Pending));
    }

    [Test]
    public void 칸_7이면_다음_칸은_1일차다()
    {
        // 준비: 7칸
        var record = new AttendanceRecord(7, Today);

        // 실행·확인: 다음 일차는 1
        Assert.That(record.NextDay, Is.EqualTo(1));
    }

    [Test]
    public void 칸_7_마지막_날짜_어제에_오늘로_받으면_칸_1_마지막_날짜_오늘인_새_값이_나온다()
    {
        // 준비: 7칸, 마지막 날짜 어제
        var record = new AttendanceRecord(7, Yesterday);

        // 실행: 오늘 받는다.
        AttendanceRecord claimed = record.Claim(Today);

        // 확인: 칸 수 1, 마지막 날짜 오늘
        Assert.That(claimed.ClaimedCount, Is.EqualTo(1));
        Assert.That(claimed.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 칸_7에_받은_뒤에도_원래_값은_7칸_마지막_날짜_어제_그대로다()
    {
        // 준비: 7칸, 마지막 날짜 어제
        var record = new AttendanceRecord(7, Yesterday);

        // 실행: 받는다.
        record.Claim(Today);

        // 확인: 원래 값은 그대로
        Assert.That(record.ClaimedCount, Is.EqualTo(7));
        Assert.That(record.LastClaimDate, Is.EqualTo(Yesterday));
    }

    [Test]
    public void 칸_6이면_다음_칸은_7일차다()
    {
        // 준비: 6칸
        var record = new AttendanceRecord(6, Yesterday);

        // 실행·확인: 다음 일차는 7
        Assert.That(record.NextDay, Is.EqualTo(7));
    }

    [Test]
    public void 칸_7_마지막_날짜_오늘이면_받을_수_없다()
    {
        // 준비: 7칸, 오늘 받음
        var record = new AttendanceRecord(7, Today);

        // 실행·확인: 받을 수 없어야 한다.
        Assert.That(record.CanClaim(Today), Is.False);
    }

    [Test]
    public void 칸_7_마지막_날짜_어제이면_받을_수_있다()
    {
        // 준비: 7칸, 어제 받음
        var record = new AttendanceRecord(7, Yesterday);

        // 실행·확인: 받을 수 있어야 한다.
        Assert.That(record.CanClaim(Today), Is.True);
    }

    [Test]
    public void 칸_6_마지막_날짜_어제이면_7일차는_오늘_받을_칸이다()
    {
        // 준비: 6칸, 마지막 날짜 어제
        var record = new AttendanceRecord(6, Yesterday);

        // 실행·확인: 마지막 칸이 오늘 받을 칸이어야 한다.
        Assert.That(record.GetSlotState(7, Today), Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 칸_6_마지막_날짜_어제이면_6일차는_받음이다()
    {
        // 준비: 6칸, 마지막 날짜 어제
        var record = new AttendanceRecord(6, Yesterday);

        // 실행·확인: 받음이어야 한다.
        Assert.That(record.GetSlotState(6, Today), Is.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 일차_1과_7은_예외_없이_상태를_돌려준다()
    {
        // 준비: 3칸, 마지막 날짜 어제
        var record = new AttendanceRecord(3, Yesterday);

        // 실행·확인: 범위 안 양 끝은 예외가 없어야 한다.
        Assert.DoesNotThrow(() => record.GetSlotState(1, Today));
        Assert.DoesNotThrow(() => record.GetSlotState(7, Today));
    }

    [Test]
    public void 칸_7_마지막_날짜_내일이면_시계_역행이라_일곱_칸_모두_받음이다()
    {
        // 준비: 7칸, 마지막 날짜 내일(시계 역행)
        var record = new AttendanceRecord(7, new DateTime(2026, 12, 9));

        // 실행·확인: 일곱 칸 모두 받음이어야 한다.
        for (int day = 1; day <= 7; day++)
        {
            Assert.That(record.GetSlotState(day, Today), Is.EqualTo(AttendanceSlotState.Claimed));
        }
    }

    [Test]
    public void 칸_7_마지막_날짜_어제_2359에_오늘_0001로_물으면_1일차는_오늘_받을_칸이다()
    {
        // 준비: 7칸, 어제 23:59에 받음
        var record = new AttendanceRecord(7, new DateTime(2026, 12, 7, 23, 59, 0));

        // 실행·확인: 오늘 00:01에 1일차는 오늘 받을 칸이어야 한다.
        Assert.That(record.GetSlotState(1, new DateTime(2026, 12, 8, 0, 1, 0)), Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void default_값이면_1일차는_오늘_받을_칸이다()
    {
        // 준비: 기본값
        AttendanceRecord record = default;

        // 실행·확인: 1일차는 오늘 받을 칸이어야 한다.
        Assert.That(record.GetSlotState(1, Today), Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 일차_0이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 3칸, 마지막 날짜 어제
        var record = new AttendanceRecord(3, Yesterday);

        // 실행·확인: 범위 밖 예외
        Assert.Throws<ArgumentOutOfRangeException>(() => record.GetSlotState(0, Today));
    }

    [Test]
    public void 일차_8이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 3칸, 마지막 날짜 어제
        var record = new AttendanceRecord(3, Yesterday);

        // 실행·확인: 범위 밖 예외
        Assert.Throws<ArgumentOutOfRangeException>(() => record.GetSlotState(8, Today));
    }

    [Test]
    public void 일차_음수_1이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 3칸, 마지막 날짜 어제
        var record = new AttendanceRecord(3, Yesterday);

        // 실행·확인: 범위 밖 예외
        Assert.Throws<ArgumentOutOfRangeException>(() => record.GetSlotState(-1, Today));
    }

    [Test]
    public void 칸_7_마지막_날짜_오늘에_Claim하면_InvalidOperationException이_난다()
    {
        // 준비: 7칸, 오늘 받음
        var record = new AttendanceRecord(7, Today);

        // 실행·확인: 받을 수 없어 예외
        Assert.Throws<InvalidOperationException>(() => record.Claim(Today));
    }
}
