using System.Threading.Tasks;

// Steam 플레이 기록을 가져오는 약속. 지금 구현은 FastAPI 서버를 부르는 HttpSteamRepository 하나다.
public interface ISteamRepository
{
    // 64비트 Steam ID로 플레이 시간 TOP 5를 가져온다. 실패해도 예외 대신 실패 결과를 돌려준다.
    Task<SteamTop5Result> GetTop5Async(string steamId);
}
