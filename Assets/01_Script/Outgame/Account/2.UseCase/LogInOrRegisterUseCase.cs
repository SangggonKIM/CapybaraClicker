// 로그인을 먼저 시도하고, 가입되지 않은 계정이면 가입시키는 일을 맡는 유스케이스 클래스.
// 서버에 닿지 못하는 등 다시 보낼 만한 실패면 재시도 규칙대로 기다렸다 처음부터 다시 시도한다.

using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public class LogInOrRegisterUseCase
{
    // onRetrying은 재시도하기 전에 몇 번째 재시도인지(1부터) 받는다.
    // 재시도까지 모두 실패하면 마지막 ServerRequestException을 그대로 던지고, 기다리는 중에 취소되면 OperationCanceledException을 던진다.
    public async UniTask<AuthResult> Execute(string email, string password, Action<int> onRetrying = null, CancellationToken cancellationToken = default)
    {
        // 입력받은 글자로 계정을 만든다.
        Account account = new Account(email, password);
        int retryCount = 0;

        while (true)
        {
            try
            {
                // 로그인(없으면 가입)을 한 번 시도하고 결과를 돌려준다.
                return await LogInOrRegister(account);
            }
            catch (ServerRequestException e) when (ServerRetryPolicy.CanRetry(retryCount, e.StatusCode))
            {
                // 다시 보낼 만한 실패면 몇 번째 재시도인지 알리고 그만큼 기다린 뒤 다시 시도한다.
                retryCount++;
                onRetrying?.Invoke(retryCount);
                await UniTask.Delay(ServerRetryPolicy.GetDelay(retryCount), cancellationToken: cancellationToken);
            }
        }
    }

    private static async UniTask<AuthResult> LogInOrRegister(Account account)
    {
        // 먼저 로그인을 시도한다.
        AuthResult result = await AccountManager.Instance.LogIn(account);

        // 서버는 없는 이메일과 틀린 비밀번호를 똑같이 401로 알려 주므로, 둘 다 가입을 시도해 본다.
        if (result.FailReason == AuthFailReason.AccountNotFound || result.FailReason == AuthFailReason.WrongPassword)
        {
            result = await AccountManager.Instance.Register(account);

            // 이미 가입된 이메일이면 비밀번호가 틀린 것이다.
            if (result.FailReason == AuthFailReason.EmailAlreadyExists)
            {
                result = AuthResult.Fail(AuthFailReason.WrongPassword);
            }
        }

        // 결과를 그대로 돌려준다.
        return result;
    }
}
