using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerAuthServiceTest : IAuthService
{
    private const string RegisterPath = "/auth/register";
    private const string LogInPath = "/auth/login";

    public async UniTask<AuthResult> LogIn(Account account)
    {
        AccountRequest request = new AccountRequest(account.Email, account.Password);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", JsonUtility.ToJson(request));

        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.AccountNotFound);
        }

        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        return new AuthResult(true, null);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        AccountRequest request = new AccountRequest(account.Email, account.Password);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", JsonUtility.ToJson(request));

        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        return new AuthResult(true, null);
    }

    public void LogOut()
    {
    }
}
