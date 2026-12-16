// 서버 요청이 예상하지 못한 응답을 받았을 때 그 응답 코드를 함께 담아 던지는 예외 클래스.

using System;

public class ServerRequestException : InvalidOperationException
{
    // 서버 응답 코드. 서버에 닿지 못했으면 0이다
    public long StatusCode { get; }

    public ServerRequestException(long statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}
