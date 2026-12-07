using System.Text.RegularExpressions;

// 이메일이 「이름@도메인.끝」 꼴인지 확인하는 명세. 앞뒤 공백은 무시한다.
public class EmailSpecification : ISpecification<string>
{
    // 공백과 @가 없는 이름, 점으로 이어진 도메인.
    private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$", RegexOptions.Compiled);

    public string ErrorMessage => "이메일은 「이름@도메인.끝」 꼴이어야 합니다.";

    public bool IsSatisfiedBy(string candidate)
    {
        // 비어 있으면 만족하지 않는다.
        if (candidate == null)
        {
            return false;
        }

        // 앞뒤 공백을 지우고 꼴을 확인한다.
        return EmailPattern.IsMatch(candidate.Trim());
    }
}
