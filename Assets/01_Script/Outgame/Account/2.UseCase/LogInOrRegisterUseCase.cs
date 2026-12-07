// 로그인을 먼저 시도하고, 가입되지 않은 계정이면 가입시키는 일을 맡는 유스케이스 클래스.

public class LogInOrRegisterUseCase
{
    public AuthResult Execute(string email, string password)
    {
        // 입력받은 글자로 계정을 만든다.
        Account account = new Account(email, password);

        // 먼저 로그인을 시도한다.
        AuthResult result = AccountManager.Instance.LogIn(account);

        // 가입되지 않은 계정이면 새로 가입시킨다.
        if (result.FailReason == AuthFailReason.AccountNotFound)
        {
            result = AccountManager.Instance.Register(account);
        }

        // 결과를 그대로 돌려준다.
        return result;
    }
}
