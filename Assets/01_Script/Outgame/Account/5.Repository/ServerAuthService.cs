using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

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
        LoginResponse login = JsonUtility.FromJson<LoginResponse>(response.Body);

        if (response.IsSuccess)
        {
            return new AuthResult(true, null, login.email, login.access_token);
        }

        if (response.StatusCode == 400)
        {
            return AuthResult.Fail(AuthFailReason.EmailAlreadyExists);
        }

        throw new ServerRequestException(response.StatusCode,
            $"가입 요청이 예상하지 못한 응답을 받았습니다: {response.StatusCode}, {response.Body}");
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        ServerResponse response = await PostAccount(LogInPath, account);
        LoginResponse login = JsonUtility.FromJson<LoginResponse>(response.Body);

        if (response.IsSuccess)
        {
            return new AuthResult(true, null, login.email, login.access_token);
        }

        if (response.StatusCode == 404)
        {
            return AuthResult.Fail(AuthFailReason.AccountNotFound);
        }

        if (response.StatusCode == 401)
        {
            return AuthResult.Fail(AuthFailReason.WrongPassword);
        }

        throw new ServerRequestException(response.StatusCode,
            $"로그인이 예상하지 못한 응답을 받았습니다: {response.StatusCode}, {response.Body}");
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
