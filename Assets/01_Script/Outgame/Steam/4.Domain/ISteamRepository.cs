using System.Threading.Tasks;
using UnityEngine;

// Steam 플레이 기록과 이미지를 가져오는 약속. 지금 구현은 HttpSteamRepository 하나다.
public interface ISteamRepository
{
    // 64비트 Steam ID로 플레이 시간 TOP 5를 가져온다. 실패해도 예외 대신 실패 결과를 돌려준다.
    Task<SteamTop5Result> GetTop5Async(string steamId);

    // 주소의 이미지를 텍스처로 받는다. 실패하면 null을 돌려준다. 받은 텍스처는 쓰는 쪽이 Destroy한다.
    Task<Texture2D> GetImageAsync(string url);
}
