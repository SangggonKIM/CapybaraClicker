// 실패한 서버 요청을 다시 보낼지, 다시 보내기 전에 얼마나 기다릴지 정하는 규칙 클래스.

using System;

public static class ServerRetryPolicy
{
    // 첫 요청이 실패한 뒤 다시 보내는 최대 횟수(첫 요청은 세지 않는다)
    public const int MaxRetryCount = 3;

    // 첫 재시도 전에 기다리는 시간. 재시도마다 두 배로 늘어난다(1초 → 2초 → 4초)
    private const double BaseDelaySeconds = 1d;

    // retryNumber번째 재시도(1부터) 전에 기다릴 시간을 돌려준다.
    public static TimeSpan GetDelay(int retryNumber)
    {
        // 1단계: 범위를 벗어난 재시도 번호는 예외로 막는다
        if (retryNumber < 1 || retryNumber > MaxRetryCount)
        {
            throw new ArgumentOutOfRangeException(nameof(retryNumber), retryNumber, $"재시도 번호는 1부터 {MaxRetryCount}까지입니다.");
        }

        // 2단계: 기본 대기 시간에 2의 (번호-1)제곱을 곱한다
        double seconds = BaseDelaySeconds * Math.Pow(2d, retryNumber - 1);
        return TimeSpan.FromSeconds(seconds);
    }

    // 지금까지 retryCount번 재시도했고 마지막 응답 코드가 statusCode일 때 한 번 더 보낼지 돌려준다.
    public static bool CanRetry(int retryCount, long statusCode)
    {
        // 횟수가 남아 있고, 다시 보내면 결과가 달라질 수 있는 실패일 때만 재시도한다
        return retryCount < MaxRetryCount && IsRetryable(statusCode);
    }

    // 다시 보내면 결과가 달라질 수 있는 실패인지 돌려준다.
    public static bool IsRetryable(long statusCode)
    {
        // 1단계: 서버에 닿지 못한 연결 실패(0)는 네트워크가 돌아오면 성공할 수 있다
        if (statusCode == 0)
        {
            return true;
        }

        // 2단계: 시간 초과(408)와 요청 과다(429)는 4xx지만 기다렸다 보내면 성공할 수 있다
        if (statusCode == 408 || statusCode == 429)
        {
            return true;
        }

        // 3단계: 서버 쪽 오류(5xx)는 일시적일 수 있다. 다만 기능이 없다는 501은 다시 보내도 같다
        return statusCode >= 500 && statusCode != 501;
    }
}
