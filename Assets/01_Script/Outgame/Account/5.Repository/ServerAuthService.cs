using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 API 서버에 가입과 로그인을 요청하고, 서버가 돌려준 상태 코드로 결과를 판정하는 일반 클래스.
public class ServerAuthService : IAuthService
{
    private const string RegisterPath = "/auth/register";
    private const string LogInPath = "/auth/login";

    public async UniTask<AuthResult> Register(Account account)
    {
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        ServerResponse response = await PostAccount(RegisterPath, account);

        if (response.IsSuccess)
        {
            return AuthResult.Success();
        }

        if (response.StatusCode == 400)
        {
            return AuthResult.Fail(AuthFailReason.EmailAlreadyExists);
        }

        throw new InvalidOperationException($"가입 요청이 예상하지 못한 응답을 받았습니다: {response.StatusCode}, {response.Body}");
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        ServerResponse response = await PostAccount(LogInPath, account);

        if (response.IsSuccess)
        {
            return AuthResult.Success();
        }

        if (response.StatusCode == 404)
        {
            return AuthResult.Fail(AuthFailReason.AccountNotFound);
        }

        if (response.StatusCode == 401)
        {
            return AuthResult.Fail(AuthFailReason.WrongPassword);
        }

        throw new InvalidOperationException($"가입 요청이 예상하지 못한 응답을 받았습니다: {response.StatusCode}, {response.Body}");
    }

    public void LogOut()
    {
    }

    private static UniTask<ServerResponse> PostAccount(string path, Account account)
    {
        AccountRequest request = new AccountRequest(account.Email, account.Password);

        string json = JsonUtility.ToJson(request);
        return ServerApi.PostAsync(path, json);
    }
}
