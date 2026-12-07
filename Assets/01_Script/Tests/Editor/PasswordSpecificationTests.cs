using NUnit.Framework;

// 비밀번호 명세가 규칙대로 답하는지 확인하는 테스트.
public class PasswordSpecificationTests
{
    [Test]
    public void 영문과_숫자가_있는_8자는_통과한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 8자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capy1234");

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }
}
