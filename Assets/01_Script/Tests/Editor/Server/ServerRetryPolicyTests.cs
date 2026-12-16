using System;
using NUnit.Framework;

// 서버 재시도 규칙(최대 3번, 1초·2초·4초 대기, 다시 보낼 만한 실패만 재시도)을 확인하는 테스트.
public class ServerRetryPolicyTests
{
    [TestCase(1, 1d)]
    [TestCase(2, 2d)]
    [TestCase(3, 4d)]
    public void 재시도마다_대기_시간이_두_배로_늘어난다(int retryNumber, double expectedSeconds)
    {
        // 실행: 재시도 번호의 대기 시간을 구한다.
        TimeSpan delay = ServerRetryPolicy.GetDelay(retryNumber);

        // 확인: 1초, 2초, 4초여야 한다.
        Assert.That(delay.TotalSeconds, Is.EqualTo(expectedSeconds));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(4)]
    public void 범위를_벗어난_재시도_번호는_예외다(int retryNumber)
    {
        // 실행·확인: 0 이하나 최대 횟수를 넘는 번호는 예외여야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => ServerRetryPolicy.GetDelay(retryNumber));
    }

    [TestCase(0)]
    [TestCase(500)]
    [TestCase(502)]
    [TestCase(503)]
    public void 연결_실패와_서버_오류는_다시_보낸다(long statusCode)
    {
        // 실행·확인: 서버에 닿지 못했거나(0) 서버 쪽 오류(5xx)면 재시도할 수 있어야 한다.
        Assert.That(ServerRetryPolicy.IsRetryable(statusCode), Is.True);
    }

    [TestCase(400)]
    [TestCase(401)]
    [TestCase(404)]
    public void 요청이_잘못된_실패는_다시_보내지_않는다(long statusCode)
    {
        // 실행·확인: 다시 보내도 같은 결과인 4xx는 재시도하지 않아야 한다.
        Assert.That(ServerRetryPolicy.IsRetryable(statusCode), Is.False);
    }

    [TestCase(200)]
    [TestCase(204)]
    public void 성공_응답은_다시_보내지_않는다(long statusCode)
    {
        // 실행·확인: 성공은 재시도 대상이 아니어야 한다.
        Assert.That(ServerRetryPolicy.IsRetryable(statusCode), Is.False);
    }

    [Test]
    public void 재시도_횟수가_남아_있으면_다시_보낸다()
    {
        // 실행·확인: 0~2번 재시도한 뒤의 연결 실패는 한 번 더 보내야 한다.
        Assert.That(ServerRetryPolicy.CanRetry(0, 0), Is.True);
        Assert.That(ServerRetryPolicy.CanRetry(ServerRetryPolicy.MaxRetryCount - 1, 503), Is.True);
    }

    [Test]
    public void 최대_횟수만큼_재시도했으면_더_보내지_않는다()
    {
        // 실행·확인: 3번 재시도한 뒤에는 연결 실패여도 멈춰야 한다.
        Assert.That(ServerRetryPolicy.CanRetry(ServerRetryPolicy.MaxRetryCount, 0), Is.False);
    }

    [Test]
    public void 다시_보낼_만한_실패가_아니면_횟수가_남아도_보내지_않는다()
    {
        // 실행·확인: 401은 첫 실패여도 재시도하지 않아야 한다.
        Assert.That(ServerRetryPolicy.CanRetry(0, 401), Is.False);
    }
}
