using System;

// Steam TOP 5 요청 하나의 결과. 성공이면 Data를, 실패면 ErrorCode와 Message를 든다.
public sealed class SteamTop5Result
{
    // 서버가 아니라 클라이언트가 정하는 오류 코드
    public const string InvalidSteamIdCode = "INVALID_STEAM_ID";
    public const string NetworkErrorCode = "NETWORK_ERROR";
    public const string InvalidResponseCode = "INVALID_RESPONSE";

    public bool IsSuccess => Data != null;
    public SteamTop5DTO Data { get; }
    public string ErrorCode { get; }
    public string Message { get; }

    private SteamTop5Result(SteamTop5DTO data, string errorCode, string message)
    {
        Data = data;
        ErrorCode = errorCode;
        Message = message;
    }

    // 성공 결과를 만든다
    public static SteamTop5Result Success(SteamTop5DTO data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        return new SteamTop5Result(data, null, null);
    }

    // 실패 결과를 만든다. 오류 코드는 비어 있으면 안 된다.
    public static SteamTop5Result Failure(string errorCode, string message)
    {
        if (string.IsNullOrEmpty(errorCode))
        {
            throw new ArgumentException("오류 코드가 비어 있습니다.", nameof(errorCode));
        }

        return new SteamTop5Result(null, errorCode, message ?? string.Empty);
    }
}
