using System;

// 이메일과 비밀번호로 이루어진 계정 값 객체. 규칙은 EmailSpecification과 PasswordSpecification이 맡는다.
public class Account
{
    private static readonly EmailSpecification EmailRule = new EmailSpecification();
    private static readonly PasswordSpecification PasswordRule = new PasswordSpecification();

    public string Email { get; }

    public string Password { get; }

    public Account(string email, string password)
    {
        // 이메일이 비어 있으면 만들 수 없다.
        if (email == null)
        {
            throw new ArgumentNullException(nameof(email), "이메일이 비어 있습니다.");
        }

        // 비밀번호가 비어 있으면 만들 수 없다.
        if (password == null)
        {
            throw new ArgumentNullException(nameof(password), "비밀번호가 비어 있습니다.");
        }

        // 앞뒤 공백을 지우고 소문자로 맞춘다.
        string normalizedEmail = email.Trim().ToLowerInvariant();

        // 이메일 명세를 만족하지 않으면 막는다.
        if (!EmailRule.IsSatisfiedBy(normalizedEmail))
        {
            throw new ArgumentException(EmailRule.ErrorMessage, nameof(email));
        }

        // 비밀번호 명세를 만족하지 않으면 막는다.
        if (!PasswordRule.IsSatisfiedBy(password))
        {
            throw new ArgumentException(PasswordRule.ErrorMessage, nameof(password));
        }

        Email = normalizedEmail;
        Password = password;
    }
}
