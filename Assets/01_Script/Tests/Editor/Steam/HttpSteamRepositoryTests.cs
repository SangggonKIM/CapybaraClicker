using System;
using NUnit.Framework;

// 서버 응답(연결 여부, 상태 코드, 본문)이 SteamTop5Result로 바르게 바뀌는지 네트워크 없이 확인하는 테스트.
public class HttpSteamRepositoryTests
{
    private const string SuccessJson =
        "{\"success\":true,\"steam_id\":\"76561198106884475\",\"nickname\":\"Lime\",\"avatar\":\"https://a/b_full.jpg\"," +
        "\"total_games\":184,\"top5_games\":[{\"rank\":1,\"app_id\":578080,\"name\":\"PUBG: BATTLEGROUNDS\",\"playtime_hours\":241.1}]}";

    [Test]
    public void 상태_200과_성공_본문이면_성공_결과다()
    {
        // 실행: 성공 응답을 바꾼다.
        SteamTop5Result result = HttpSteamRepository.ParseResponse(true, 200, SuccessJson);

        // 확인: 성공이고 데이터가 담겨 있어야 한다.
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.ErrorCode, Is.Null);
        Assert.That(result.Data.nickname, Is.EqualTo("Lime"));
        Assert.That(result.Data.top5_games, Has.Count.EqualTo(1));
    }

    [TestCase(404, "USER_NOT_FOUND", "Steam 유저를 찾을 수 없습니다.")]
    [TestCase(403, "PRIVATE_PROFILE", "비공개 프로필입니다.")]
    [TestCase(400, "INVALID_STEAM_ID", "Steam ID는 7656119로 시작하는 17자리 숫자여야 합니다.")]
    [TestCase(502, "STEAM_API_ERROR", "Steam 서버 응답에 문제가 있습니다.")]
    public void 서버가_정한_오류_본문이면_그_코드와_문구를_그대로_쓴다(int statusCode, string errorCode, string message)
    {
        // 준비: 서버가 보내는 오류 모양의 본문을 만든다.
        string body = $"{{\"success\":false,\"error_code\":\"{errorCode}\",\"message\":\"{message}\"}}";

        // 실행: 바꾼다.
        SteamTop5Result result = HttpSteamRepository.ParseResponse(true, statusCode, body);

        // 확인: 실패이고 코드와 문구가 그대로여야 한다.
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Data, Is.Null);
        Assert.That(result.ErrorCode, Is.EqualTo(errorCode));
        Assert.That(result.Message, Is.EqualTo(message));
    }

    [Test]
    public void 서버에_닿지_못하면_네트워크_오류다()
    {
        // 실행: 연결 실패(상태 코드 0, 본문 없음)를 바꾼다.
        SteamTop5Result result = HttpSteamRepository.ParseResponse(false, 0, null);

        // 확인: 네트워크 오류여야 한다.
        Assert.That(result.ErrorCode, Is.EqualTo(SteamTop5Result.NetworkErrorCode));
        Assert.That(result.Message, Is.Not.Empty);
    }

    [Test]
    public void 본문이_HTML이면_알_수_없는_응답이다()
    {
        // 실행: JSON이 아닌 500 오류 페이지를 바꾼다.
        SteamTop5Result result = HttpSteamRepository.ParseResponse(true, 500, "<html><body>Internal Server Error</body></html>");

        // 확인: 예외 없이 알 수 없는 응답이어야 한다.
        Assert.That(result.ErrorCode, Is.EqualTo(SteamTop5Result.InvalidResponseCode));
        Assert.That(result.Message, Does.Contain("500"));
    }

    [Test]
    public void FastAPI_기본_404_본문이면_알_수_없는_응답이다()
    {
        // 실행: 주소가 틀렸을 때 FastAPI가 주는 기본 본문을 바꾼다.
        SteamTop5Result result = HttpSteamRepository.ParseResponse(true, 404, "{\"detail\":\"Not Found\"}");

        // 확인: error_code가 없으므로 알 수 없는 응답이어야 한다.
        Assert.That(result.ErrorCode, Is.EqualTo(SteamTop5Result.InvalidResponseCode));
    }

    [Test]
    public void 상태_200인데_success가_false면_알_수_없는_응답이다()
    {
        // 실행: 모양이 어긋난 200 응답을 바꾼다.
        SteamTop5Result result = HttpSteamRepository.ParseResponse(true, 200, "{\"success\":false}");

        // 확인: 성공으로 보지 않아야 한다.
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorCode, Is.EqualTo(SteamTop5Result.InvalidResponseCode));
    }

    [TestCase("")]
    [TestCase(null)]
    public void 상태_200인데_본문이_비면_알_수_없는_응답이다(string body)
    {
        // 실행: 본문이 빈 200 응답을 바꾼다.
        SteamTop5Result result = HttpSteamRepository.ParseResponse(true, 200, body);

        // 확인: 예외 없이 알 수 없는 응답이어야 한다.
        Assert.That(result.ErrorCode, Is.EqualTo(SteamTop5Result.InvalidResponseCode));
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void Steam_ID가_비면_요청하지_않고_잘못된_ID_결과다(string steamId)
    {
        // 준비: 닿을 수 없는 주소로 저장소를 만든다 (요청을 보내면 네트워크 오류가 나야 한다).
        HttpSteamRepository repository = new HttpSteamRepository("http://127.0.0.1:1");

        // 실행: 빈 ID로 요청한다. 요청 전에 끝나므로 바로 완료된다.
        SteamTop5Result result = repository.GetTop5Async(steamId).Result;

        // 확인: 네트워크 오류가 아니라 잘못된 ID여야 한다.
        Assert.That(result.ErrorCode, Is.EqualTo(SteamTop5Result.InvalidSteamIdCode));
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void 이미지_주소가_비면_요청하지_않고_null이다(string url)
    {
        // 준비: 닿을 수 없는 주소로 저장소를 만든다.
        HttpSteamRepository repository = new HttpSteamRepository("http://127.0.0.1:1");

        // 실행: 빈 주소로 요청한다. 요청 전에 끝나므로 바로 완료된다.
        UnityEngine.Texture2D texture = repository.GetImageAsync(url).Result;

        // 확인: null이어야 한다.
        Assert.That(texture, Is.Null);
    }

    [TestCase("")]
    [TestCase("  ")]
    [TestCase(null)]
    public void 서버_주소가_비면_만들_수_없다(string baseUrl)
    {
        // 실행·확인: 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new HttpSteamRepository(baseUrl));
    }

    [Test]
    public void 실패_결과의_오류_코드가_비면_만들_수_없다()
    {
        // 실행·확인: 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => SteamTop5Result.Failure("", "문구"));
    }
}
