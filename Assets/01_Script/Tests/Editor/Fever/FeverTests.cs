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

    [Test]
    public void 게이지_29에서_클릭하면_true를_돌려준다()
    {
        // 준비: 게이지 29의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 29);

        // 실행·확인: 30번째 클릭은 true를 돌려줘야 한다.
        Assert.That(fever.TryAddClick(), Is.True);
    }

    [Test]
    public void 게이지_29에서_클릭하면_피버가_시작된다()
    {
        // 준비: 게이지 29의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 29);

        // 실행: 30번째 클릭을 넣는다.
        fever.TryAddClick();

        // 확인: 피버 중이어야 한다.
        Assert.That(fever.IsFever, Is.True);
    }

    [Test]
    public void 게이지_29에서_클릭해_피버가_시작되면_게이지는_30이다()
    {
        // 준비: 게이지 29의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 29);

        // 실행: 30번째 클릭을 넣는다.
        fever.TryAddClick();

        // 확인: 게이지는 30이어야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(30));
    }

    [Test]
    public void 게이지_0이고_피버가_아니면_배율은_1이다()
    {
        // 준비: 게이지 0의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));

        // 실행·확인: 배율은 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1d));
    }

    [Test]
    public void 서른_번_눌러_피버가_시작되면_배율은_2다()
    {
        // 준비: 30번 눌러 피버를 시작한다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 30);

        // 실행·확인: 배율은 2여야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2d));
    }

    [Test]
    public void 게이지_28에서_클릭하면_피버가_아니다()
    {
        // 준비: 게이지 28의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 28);

        // 실행: 29번째 클릭을 넣는다.
        fever.TryAddClick();

        // 확인: 피버가 아니어야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void 게이지_29이고_피버가_아니면_배율은_1이다()
    {
        // 준비: 게이지 29의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 29);

        // 실행·확인: 배율은 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1d));
    }

    [Test]
    public void 필요_클릭_수가_1이면_첫_클릭에_true를_돌려주고_피버가_시작된다()
    {
        // 준비: 필요 클릭 수 1의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(1, Duration));

        // 실행: 첫 클릭을 넣는다.
        bool result = fever.TryAddClick();

        // 확인: true를 돌려주고 피버 중이어야 한다.
        Assert.That(result, Is.True);
        Assert.That(fever.IsFever, Is.True);
    }

    [Test]
    public void 피버_중에_클릭_5번은_모두_false를_돌려준다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 30);

        // 실행·확인: 5번 모두 false여야 한다.
        for (int i = 0; i < 5; i++)
        {
            Assert.That(fever.TryAddClick(), Is.False);
        }
    }

    [Test]
    public void 피버_중에_클릭_5번을_해도_게이지는_30이다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 30);

        // 실행: 클릭을 5번 더 넣는다.
        AddClicks(fever, 5);

        // 확인: 게이지는 30 그대로여야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(30));
    }

    [Test]
    public void 피버_중에_클릭_5번을_해도_피버는_계속된다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 30);

        // 실행: 클릭을 5번 더 넣는다.
        AddClicks(fever, 5);

        // 확인: 피버 중 그대로여야 한다.
        Assert.That(fever.IsFever, Is.True);
    }

    [Test]
    public void 피버_중에_클릭_5번을_해도_배율은_2다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 30);

        // 실행: 클릭을 5번 더 넣는다.
        AddClicks(fever, 5);

        // 확인: 배율은 2 그대로여야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2d));
    }

    [Test]
    public void 피버가_막_시작됐으면_남은_시간은_10이다()
    {
        // 준비: 30번 눌러 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행·확인: 남은 시간은 10이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(10f).Within(1e-6));
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_9점9면_false를_돌려준다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행·확인: 9.9초가 흘러도 끝나지 않아 false여야 한다.
        Assert.That(fever.Tick(9.9f), Is.False);
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_9점9면_피버는_계속된다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행: 9.9초를 흘린다.
        fever.Tick(9.9f);

        // 확인: 피버 중이어야 한다.
        Assert.That(fever.IsFever, Is.True);
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_5면_남은_시간은_5다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행: 5초를 흘린다.
        fever.Tick(5f);

        // 확인: 남은 시간은 5여야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(5f).Within(1e-6));
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_5를_두_번_하면_두_번째가_true를_돌려준다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행: 5초를 두 번 흘린다.
        fever.Tick(5f);
        bool second = fever.Tick(5f);

        // 확인: 두 번째는 true여야 한다.
        Assert.That(second, Is.True);
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_5를_두_번_하면_피버가_아니다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행: 5초를 두 번 흘린다.
        fever.Tick(5f);
        fever.Tick(5f);

        // 확인: 피버가 끝나야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_5를_두_번_하면_게이지는_0이다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행: 5초를 두 번 흘린다.
        fever.Tick(5f);
        fever.Tick(5f);

        // 확인: 게이지는 0이어야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(0));
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_5를_두_번_하면_배율은_1이다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행: 5초를 두 번 흘린다.
        fever.Tick(5f);
        fever.Tick(5f);

        // 확인: 배율은 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1d));
    }

    [Test]
    public void Tick_15로_피버가_끝난_뒤_클릭_1번이면_게이지는_1이다()
    {
        // 준비: 피버를 시작해 15초로 끝낸다.
        Fever fever = CreateStartedFever();
        fever.Tick(15f);

        // 실행: 클릭을 1번 넣는다.
        fever.TryAddClick();

        // 확인: 게이지는 1이어야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(1));
    }

    [Test]
    public void 피버가_끝난_뒤_30번_누르면_다시_피버가_시작된다()
    {
        // 준비: 피버를 시작해 끝낸다.
        Fever fever = CreateStartedFever();
        fever.Tick(15f);

        // 실행: 30번 누른다.
        AddClicks(fever, 30);

        // 확인: 피버 중이어야 한다.
        Assert.That(fever.IsFever, Is.True);
    }

    [Test]
    public void 피버가_끝난_뒤_30번_눌러_다시_시작되면_남은_시간은_10이다()
    {
        // 준비: 피버를 시작해 끝낸다.
        Fever fever = CreateStartedFever();
        fever.Tick(15f);

        // 실행: 30번 눌러 다시 시작한다.
        AddClicks(fever, 30);

        // 확인: 남은 시간은 10이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(10f).Within(1e-6));
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_5를_한_번_하면_false를_돌려준다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행·확인: 5초만 흘렀으니 false여야 한다.
        Assert.That(fever.Tick(5f), Is.False);
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_10이면_true를_돌려준다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행·확인: 정확히 10초면 끝나 true여야 한다.
        Assert.That(fever.Tick(10f), Is.True);
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_10이면_피버가_아니다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행: 10초를 흘린다.
        fever.Tick(10f);

        // 확인: 피버가 끝나야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_15면_true를_돌려준다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행·확인: 10초를 넘겨도 true여야 한다.
        Assert.That(fever.Tick(15f), Is.True);
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_15면_게이지는_0이다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행: 15초를 흘린다.
        fever.Tick(15f);

        // 확인: 게이지는 0이어야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(0));
    }

    [Test]
    public void 피버가_막_시작된_뒤_Tick_15면_남은_시간은_0이다()
    {
        // 준비: 피버를 시작한다.
        Fever fever = CreateStartedFever();

        // 실행: 15초를 흘린다.
        fever.Tick(15f);

        // 확인: 넘친 시간이 음수로 남지 않고 0이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    [Test]
    public void Tick_15로_피버가_끝난_뒤_Tick_1이면_false를_돌려준다()
    {
        // 준비: 피버를 시작해 15초로 끝낸다.
        Fever fever = CreateStartedFever();
        fever.Tick(15f);

        // 실행·확인: 이미 끝났으니 false여야 한다.
        Assert.That(fever.Tick(1f), Is.False);
    }

    [Test]
    public void Tick_15로_피버가_끝난_뒤_Tick_1을_해도_게이지는_0이다()
    {
        // 준비: 피버를 시작해 15초로 끝낸다.
        Fever fever = CreateStartedFever();
        fever.Tick(15f);

        // 실행: 1초를 더 흘린다.
        fever.Tick(1f);

        // 확인: 게이지는 0 그대로여야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(0));
    }

    [Test]
    public void 피버가_아니고_게이지_12에서_Tick_3이면_false를_돌려준다()
    {
        // 준비: 게이지 12의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 12);

        // 실행·확인: 피버가 아니니 false여야 한다.
        Assert.That(fever.Tick(3f), Is.False);
    }

    [Test]
    public void 피버가_아니고_게이지_12에서_Tick_3을_해도_게이지는_12다()
    {
        // 준비: 게이지 12의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 12);

        // 실행: 3초를 흘린다.
        fever.Tick(3f);

        // 확인: 게이지는 12 그대로여야 한다.
        Assert.That(fever.GaugeCount, Is.EqualTo(12));
    }

    [Test]
    public void 피버가_아니고_게이지_12에서_Tick_3을_해도_피버가_아니다()
    {
        // 준비: 게이지 12의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, 12);

        // 실행: 3초를 흘린다.
        fever.Tick(3f);

        // 확인: 피버가 아닌 채여야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void 피버가_아니고_게이지_0에서_Tick_3을_해도_남은_시간은_0이다()
    {
        // 준비: 게이지 0의 피버를 만든다.
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));

        // 실행: 3초를 흘린다.
        fever.Tick(3f);

        // 확인: 남은 시간은 0 그대로여야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    // 30번 눌러 피버를 시작한 Fever를 만든다.
    private static Fever CreateStartedFever()
    {
        Fever fever = new Fever(CreateSpec(RequiredClicks, Duration));
        AddClicks(fever, RequiredClicks);
        return fever;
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
