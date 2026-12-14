using System;
using UnityEngine;

// APITest 씬에서 Steam TOP 5 요청을 시험하고 결과를 Console에 찍는다.
public class SteamTop5RequestTest : MonoBehaviour
{
    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";
    [SerializeField] private string _steamId = "76561198106884475";

    private async void Start()
    {
        try
        {
            // 1단계: 서버에 TOP 5를 요청한다
            ISteamRepository repository = new HttpSteamRepository(_baseUrl);
            SteamTop5Result result = await repository.GetTop5Async(_steamId);

            // 2단계: 기다리는 사이 오브젝트가 사라졌으면 아무것도 하지 않는다
            if (this == null)
            {
                return;
            }

            // 3단계: 실패면 코드와 문구를 찍는다
            if (!result.IsSuccess)
            {
                Debug.LogWarning($"Steam TOP 5 요청 실패 [{result.ErrorCode}] {result.Message}");
                return;
            }

            // 4단계: 성공이면 프로필과 TOP 5를 찍는다
            SteamTop5DTO data = result.Data;
            Debug.Log($"{data.nickname} (보유 게임 {data.total_games}개)");
            foreach (SteamGameDTO game in data.top5_games)
            {
                Debug.Log($"{game.rank}위 {game.name} : {game.playtime_hours:0.0}시간");
            }
        }
        catch (Exception exception)
        {
            // async void에서 예외가 밖으로 새지 않게 막는다
            Debug.LogError($"Steam TOP 5 요청 중 오류가 났습니다. {exception.Message}");
        }
    }
}
