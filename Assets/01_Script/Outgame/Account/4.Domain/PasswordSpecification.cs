// 비밀번호가 8~30자이고 영문과 숫자가 하나 이상씩 있는지 확인하는 명세.
public class PasswordSpecification : ISpecification<string>
{
    public const int MinLength = 8;
    public const int MaxLength = 30;

    public string ErrorMessage => $"비밀번호는 {MinLength}~{MaxLength}자이며 영문과 숫자가 하나 이상씩 있어야 합니다.";

    public bool IsSatisfiedBy(string candidate)
    {
        // 비어 있으면 만족하지 않는다.
        if (candidate == null)
        {
            return false;
        }

        // 길이가 8~30자인지 본다.
        if (candidate.Length < MinLength || candidate.Length > MaxLength)
        {
            return false;
        }

        // 영문과 숫자가 하나 이상씩 있는지 센다.
        bool hasLetter = false;
        bool hasDigit = false;
        foreach (char c in candidate)
        {
            if (c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z')
            {
                hasLetter = true;
            }
            else if (c >= '0' && c <= '9')
            {
                hasDigit = true;
            }
        }

        // 영문과 숫자가 모두 있을 때만 만족한다.
        return hasLetter && hasDigit;
    }
}
