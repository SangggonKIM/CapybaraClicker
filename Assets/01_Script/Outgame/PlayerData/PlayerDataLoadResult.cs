// 서버에서 플레이어 데이터를 불러온 결과(성공 여부, 응답 코드, 불러온 데이터)를 담는 클래스.

public sealed class PlayerDataLoadResult
{
    public bool IsSuccess { get; }

    // 서버 응답 코드. 서버에 닿지 못했으면 0이다
    public long StatusCode { get; }

    // 성공했을 때만 값이 있다
    public PlayerData Data { get; }

    private PlayerDataLoadResult(bool isSuccess, long statusCode, PlayerData data)
    {
        IsSuccess = isSuccess;
        StatusCode = statusCode;
        Data = data;
    }

    public static PlayerDataLoadResult Success(long statusCode, PlayerData data)
    {
        return new PlayerDataLoadResult(true, statusCode, data);
    }

    public static PlayerDataLoadResult Failure(long statusCode)
    {
        return new PlayerDataLoadResult(false, statusCode, null);
    }
}
