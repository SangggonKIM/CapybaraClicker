using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// FastAPI 서버(steam-server)에 Steam TOP 5를 요청하고, 응답을 SteamTop5Result로 바꾼다.
public class HttpSteamRepository : ISteamRepository
{
    private const string Top5Path = "/api/steam/top5/";
    private const int TimeoutSeconds = 15;
    private const long HttpOk = 200;

    private readonly string _baseUrl;

    public HttpSteamRepository(string baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new ArgumentException("서버 주소가 비어 있습니다.", nameof(baseUrl));
        }

        _baseUrl = baseUrl.TrimEnd('/');
    }

    public async Task<SteamTop5Result> GetTop5Async(string steamId)
    {
        // 1단계: Steam ID가 비었으면 요청하지 않는다 (빈 주소는 서버의 다른 404로 가기 때문이다)
        if (string.IsNullOrWhiteSpace(steamId))
        {
            return SteamTop5Result.Failure(SteamTop5Result.InvalidSteamIdCode, "Steam ID를 입력해 주세요.");
        }

        // 2단계: 주소에 안전한 글자로 바꿔 요청을 보낸다
        string url = _baseUrl + Top5Path + UnityWebRequest.EscapeURL(steamId.Trim());
        using UnityWebRequest request = UnityWebRequest.Get(url);
        request.timeout = TimeoutSeconds;
        await request.SendWebRequest();

        // 3단계: 서버에 닿았는지와 응답 본문으로 결과를 만든다
        bool reachedServer = request.result != UnityWebRequest.Result.ConnectionError;
        return ParseResponse(reachedServer, request.responseCode, request.downloadHandler?.text);
    }

    public async Task<Texture2D> GetImageAsync(string url)
    {
        // 1단계: 주소가 비었으면 요청하지 않는다
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        // 2단계: 이미지를 요청한다
        using UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        request.timeout = TimeoutSeconds;
        await request.SendWebRequest();

        // 3단계: 실패(연결 실패, 404 등)면 null, 성공이면 텍스처를 돌려준다
        if (request.result != UnityWebRequest.Result.Success)
        {
            return null;
        }

        return DownloadHandlerTexture.GetContent(request);
    }

    // 응답을 결과로 바꾼다. 네트워크 없이 테스트할 수 있게 따로 둔다.
    public static SteamTop5Result ParseResponse(bool reachedServer, long statusCode, string body)
    {
        // 1단계: 서버에 닿지 못했으면(연결 실패, 시간 초과) 네트워크 오류다
        if (!reachedServer)
        {
            return SteamTop5Result.Failure(SteamTop5Result.NetworkErrorCode, "서버에 연결할 수 없습니다.");
        }

        try
        {
            // 2단계: 200이면 성공 응답으로 읽는다
            if (statusCode == HttpOk)
            {
                SteamTop5DTO data = JsonUtility.FromJson<SteamTop5DTO>(body);
                if (data == null || !data.success)
                {
                    return InvalidResponse(statusCode);
                }

                return SteamTop5Result.Success(data);
            }

            // 3단계: 그 밖이면 서버가 정한 오류 응답으로 읽는다
            SteamErrorDTO error = JsonUtility.FromJson<SteamErrorDTO>(body);
            if (error == null || string.IsNullOrEmpty(error.error_code))
            {
                return InvalidResponse(statusCode);
            }

            return SteamTop5Result.Failure(error.error_code, error.message);
        }
        catch (ArgumentException)
        {
            // 4단계: 본문이 JSON이 아니면(예: HTML 오류 페이지) 알 수 없는 응답이다
            return InvalidResponse(statusCode);
        }
    }

    private static SteamTop5Result InvalidResponse(long statusCode)
    {
        return SteamTop5Result.Failure(
            SteamTop5Result.InvalidResponseCode,
            $"서버 응답을 읽을 수 없습니다. (HTTP {statusCode})");
    }
}
