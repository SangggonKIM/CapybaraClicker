// 게임 API 서버에 요청을 보내고 응답(ServerResponse)을 반환하는 정적 클래스

using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

public class ServerApi
{
    // 서버의 주소
    private const string BaseUrl = "https://kapybara-server.onrender.com";

    // 유니테스크란 기존 C# 태스크를 좀 더 유니티에 맞게 개조한 외부 라이브러리
    // - 클래스 대신 구조체를 씀으로써 매번 메모리 힙 할당 X
    // - 유니티 이벤트 사이클에 맞춘 여러 추가 비동기 함수들이 있음
    public static async UniTask<ServerResponse> GetAsync(string path, string accessToken = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. GET 요청을 만든다.
        using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
        {
            // 3. 요청을 보낸다. (비동기 함수이기 때문에 기다려야 한다.)
            // 4. 요청을 보낸다. (비동기 함수이기 때문에 기다려야 한다.)
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            }

            try
            {
                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                // 응답 코드가 0이면 서버에 닿지 못한 연결 실패이므로 기록한다. 404 같은 응답 코드의 판정은 호출한 쪽이 맡는다.
                if (request.responseCode == 0)
                {
                    Debug.LogError($"서버에 연결하지 못했습니다.: {path}, {e.Message}");
                }
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public static async UniTask<ServerResponse> PostAsync(string path, string json, string accessToken = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. POST 요청을 만든다.
        using (UnityWebRequest request = new UnityWebRequest(finalUrl, UnityWebRequest.kHttpVerbPOST))
        {
            // 3. JSON 문자열을 바이트로 바꿔 본문에 담고, 응답을 받을 핸들러와 JSON 헤더를 설정한다.
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            // 4. 요청을 보낸다. (비동기 함수이기 때문에 기다려야 한다.)
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            }

            try
            {
                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                // 응답 코드가 0이면 서버에 닿지 못한 연결 실패이므로 기록한다. 404 같은 응답 코드의 판정은 호출한 쪽이 맡는다.
                if (request.responseCode == 0)
                {
                    Debug.LogError($"서버에 연결하지 못했습니다.: {path}, {e.Message}");
                }
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}
