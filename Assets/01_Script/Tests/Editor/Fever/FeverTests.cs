using System;
using System.Reflection;
using NUnit.Framework;

// Fever 엔티티가 기획 값 검사와 게이지 규칙을 지키는지 확인하는 테스트.
public class FeverTests
{
    private const int RequiredClicks = 30;
    private const float Duration = 10f;

    [Test]
    public void 필요_클릭_수_30_피버_시간_10으로_만들면_게이지는_0이다()
    {
        // 실행: 기본 기획 값으로 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));

        // 확인: 게이지는 0이어야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(0));
    }

    [Test]
    public void 필요_클릭_수_30_피버_시간_10으로_만들면_피버가_아니다()
    {
        // 실행: 기본 기획 값으로 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));

        // 확인: 피버 중이 아니어야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void 게이지_0에서_클릭_1번이면_게이지는_1이다()
    {
        // 준비: 게이지 0의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));

        // 실행: 클릭을 1번 넣는다.
        fever.TryAddClick();

        // 확인: 게이지는 1이어야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(1));
    }

    [Test]
    public void 게이지_0에서_클릭_29번이면_게이지는_29다()
    {
        // 준비: 게이지 0의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));

        // 실행: 클릭을 29번 넣는다.
        AddClicks(fever, 29);

        // 확인: 게이지는 29여야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(29));
    }

    [Test]
    public void 게이지_0에서_클릭_29번이면_피버가_아니다()
    {
        // 준비: 게이지 0의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));

        // 실행: 클릭을 29번 넣는다.
        AddClicks(fever, 29);

        // 확인: 피버 중이 아니어야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void 게이지_0이면_퍼센트는_0이다()
    {
        // 준비: 게이지 0의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));

        // 실행·확인: 퍼센트는 0이어야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(0));
    }

    [Test]
    public void 게이지_1이면_퍼센트는_3이다()
    {
        // 준비: 게이지 1의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 1);

        // 실행·확인: 3.33…을 내린 3이어야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(3));
    }

    [Test]
    public void 게이지_29이면_퍼센트는_96이다()
    {
        // 준비: 게이지 29의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 29);

        // 실행·확인: 96.66…을 내린 96이어야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(96));
    }

    [Test]
    public void 게이지_15이면_퍼센트는_50이다()
    {
        // 준비: 게이지 15의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 15);

        // 실행·확인: 퍼센트는 50이어야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(50));
    }

    [Test]
    public void 게이지_15이면_비율은_0점5다()
    {
        // 준비: 게이지 15의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 15);

        // 실행·확인: 비율은 0.5여야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.5f).Within(1e-6));
    }

    [Test]
    public void 필요_클릭_수가_1이면_예외_없이_만들어지고_게이지는_0이다()
    {
        // 실행: 가장 작은 필요 클릭 수로 만든다.
        Fever fever = null;
        Assert.DoesNotThrow(() => fever = new Fever(CreateSpec(1, Duration)));

        // 확인: 게이지는 0이어야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(0));
    }

    [Test]
    public void 피버_시간이_0점01이면_예외_없이_만들어진다()
    {
        // 실행·확인: 0보다 큰 작은 피버 시간은 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => new Fever(CreateSpec(RequiredClicks, 0.01f)));
    }

    [Test]
    public void 게이지_0이면_비율은_0이다()
    {
        // 준비: 게이지 0의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));

        // 실행·확인: 비율은 0이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
    }

    [Test]
    public void 게이지_29이면_비율은_30분의_29이고_1보다_작다()
    {
        // 준비: 게이지 29의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 29);

        // 실행·확인: 29/30이고 1보다 작아야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(29f / 30f).Within(1e-6));
        Assert.That(fever.GaugeRatio, Is.LessThan(1f));
    }

    [Test]
    public void 게이지_28에서_29번째_클릭은_false를_돌려주고_게이지는_29다()
    {
        // 준비: 게이지 28의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 28);

        // 실행: 29번째 클릭을 넣는다.
        bool result = fever.TryAddClick();

        // 확인: false를 돌려주고 게이지는 29여야 한다.
        Assert.That(result, Is.False);
        Assert.That(fever.GaugeCount, Is.EqualTo(29));
    }

    [Test]
    public void spec이_null이면_만들_수_없다()
    {
        // 실행·확인: null 기획 값으로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new Fever(null));
    }

    [Test]
    public void 필요_클릭_수가_0이면_만들_수_없다()
    {
        // 실행·확인: 필요 클릭 수 0이면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(0, Duration)));
    }

    [Test]
    public void 필요_클릭_수가_음수_1이면_만들_수_없다()
    {
        // 실행·확인: 필요 클릭 수 -1이면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(-1, Duration)));
    }

    [Test]
    public void 피버_시간이_0이면_만들_수_없다()
    {
        // 실행·확인: 피버 시간 0이면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(RequiredClicks, 0f)));
    }

    [Test]
    public void 피버_시간이_음수_1이면_만들_수_없다()
    {
        // 실행·확인: 피버 시간 -1이면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(RequiredClicks, -1f)));
    }

    [Test]
    public void 피버_시간이_NaN이면_만들_수_없다()
    {
        // 실행·확인: 피버 시간 NaN이면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(RequiredClicks, float.NaN)));
    }

    // 클릭을 count번 넣는다.
    private static void AddClicks(Fever fever, int count)
    {
        for (int i = 0; i < count; i++)
        {
            fever.TryAddClick();
        }
    }

    // 테스트용 기획 값을 만든다. FeverSpec은 Inspector 값만 있어 리플렉션으로 채운다.
    private static FeverSpec CreateSpec(int requiredClicks, float duration)
    {
        FeverSpec spec = new FeverSpec();
        SetField(spec, "_requiredClicks", requiredClicks);
        SetField(spec, "_duration", duration);
        return spec;
    }

    private static void SetField(FeverSpec spec, string fieldName, object value)
    {
        // 비공개 필드를 이름으로 찾아 값을 넣는다.
        FieldInfo field = typeof(FeverSpec).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(spec, value);
    }
}
