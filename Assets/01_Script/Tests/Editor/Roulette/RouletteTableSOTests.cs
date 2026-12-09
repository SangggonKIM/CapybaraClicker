using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// 룰렛 칸 표가 값의 조건을 검사하고, 가중치 합을 구하고, roll로 당첨 칸을 고르는지 확인하는 테스트.
public class RouletteTableSOTests
{
    private RouletteTableSO _table;

    [SetUp]
    public void SetUp()
    {
        // 테스트마다 새 칸 표를 만든다.
        _table = ScriptableObject.CreateInstance<RouletteTableSO>();
    }

    [TearDown]
    public void TearDown()
    {
        // 만든 칸 표를 지운다.
        Object.DestroyImmediate(_table);
    }

    // ---------- 태스크 1: 값 검사와 가중치 합 ----------

    [Test]
    public void 첫_값_칸_표는_조건을_모두_지켜_오류가_없다()
    {
        // 준비: 갯수 1·2·3·5·10·30, 가중치 30/25/20/15/8/2
        SetSlots(CreateFirstTable());

        // 실행·확인: 오류 문구 목록이 비어 있어야 한다.
        Assert.That(_table.Validate(), Is.Empty);
    }

    [Test]
    public void 칸이_5개이면_칸_수_위반_문구가_하나_나온다()
    {
        // 준비: 첫 값에서 한 칸을 뺀다.
        List<RouletteSlot> slots = CreateFirstTable();
        slots.RemoveAt(slots.Count - 1);
        SetSlots(slots);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 칸 수 위반 하나만 나온다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("5개"));
    }

    [Test]
    public void 칸이_7개이면_칸_수_위반_문구가_하나_나온다()
    {
        // 준비: 첫 값에 한 칸을 더한다.
        List<RouletteSlot> slots = CreateFirstTable();
        slots.Add(new RouletteSlot(CurrencyType.Gem, 1, 1));
        SetSlots(slots);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 칸 수 위반 하나만 나온다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("7개"));
    }

    [Test]
    public void 칸_2의_갯수가_0이면_갯수_위반_문구가_나온다()
    {
        // 준비: 칸 2의 갯수를 0으로 둔다.
        List<RouletteSlot> slots = CreateFirstTable();
        slots[2] = new RouletteSlot(CurrencyType.Gem, 0, 20);
        SetSlots(slots);

        // 실행·확인: 칸 2의 갯수 위반이 나온다.
        Assert.That(_table.Validate(), Has.Exactly(1).Contains("칸 2의 보상 갯수"));
    }

    [Test]
    public void 칸_3의_가중치가_음수이면_가중치_위반_문구가_나온다()
    {
        // 준비: 칸 3의 가중치를 -1로 둔다.
        List<RouletteSlot> slots = CreateFirstTable();
        slots[3] = new RouletteSlot(CurrencyType.Gem, 5, -1);
        SetSlots(slots);

        // 실행·확인: 칸 3의 가중치 위반이 나온다.
        Assert.That(_table.Validate(), Has.Exactly(1).Contains("칸 3의 가중치"));
    }

    [Test]
    public void 여섯_칸_모두_가중치가_0이면_가중치_합_위반_문구가_나온다()
    {
        // 준비: 가중치를 모두 0으로 둔다.
        SetSlots(CreateTableWithWeights(0, 0, 0, 0, 0, 0));

        // 실행·확인: 가중치 합 위반이 나온다.
        Assert.That(_table.Validate(), Has.Exactly(1).Contains("가중치의 합"));
    }

    [Test]
    public void 칸_4의_가중치만_0이면_허용되어_오류가_없다()
    {
        // 준비: 칸 4만 가중치 0
        SetSlots(CreateTableWithWeights(30, 25, 20, 15, 0, 2));

        // 실행·확인: 오류 문구 목록이 비어 있어야 한다.
        Assert.That(_table.Validate(), Is.Empty);
    }

    [Test]
    public void 칸_목록이_null이면_칸_수와_가중치_합_위반이_나온다()
    {
        // 준비: 칸 목록을 null로 둔다.
        SetSlots(null);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = _table.Validate();

        // 확인: 0칸으로 보고 두 위반이 나온다.
        Assert.That(errors, Has.Exactly(1).Contains("0개"));
        Assert.That(errors, Has.Exactly(1).Contains("가중치의 합"));
    }

    [Test]
    public void 첫_값_칸_표의_가중치_합은_100이다()
    {
        // 준비: 첫 값
        SetSlots(CreateFirstTable());

        // 실행·확인: 30+25+20+15+8+2 = 100
        Assert.That(_table.TotalWeight, Is.EqualTo(100));
    }

    [Test]
    public void 새_칸_표의_회전_시간은_3초다()
    {
        // 실행·확인: 기본 회전 시간
        Assert.That(_table.SpinDuration, Is.EqualTo(3f));
    }

    // ---------- 태스크 2: 가중치 뽑기 ----------

    [TestCase(0, 0)]
    [TestCase(29, 0)]
    [TestCase(30, 1)]
    [TestCase(54, 1)]
    [TestCase(55, 2)]
    [TestCase(74, 2)]
    [TestCase(75, 3)]
    [TestCase(89, 3)]
    [TestCase(90, 4)]
    [TestCase(97, 4)]
    [TestCase(98, 5)]
    [TestCase(99, 5)]
    public void 가중치_30_25_20_15_8_2에서_roll이_누적_경계에_걸리면_정해진_칸이_뽑힌다(int roll, int expectedIndex)
    {
        // 준비: 첫 값
        SetSlots(CreateFirstTable());

        // 실행·확인: roll < 누적값이 처음 참이 되는 칸
        Assert.That(_table.PickIndex(roll), Is.EqualTo(expectedIndex));
    }

    [Test]
    public void 칸_1의_가중치가_0이면_모든_roll에서_칸_1은_뽑히지_않는다()
    {
        // 준비: 30/0/20/15/8/2
        SetSlots(CreateTableWithWeights(30, 0, 20, 15, 8, 2));

        // 실행·확인: 0부터 TotalWeight - 1까지 넣어도 칸 1은 나오지 않는다.
        for (int roll = 0; roll < _table.TotalWeight; roll++)
        {
            Assert.That(_table.PickIndex(roll), Is.Not.EqualTo(1), $"roll {roll}");
        }
    }

    [Test]
    public void 칸_3만_가중치가_있으면_모든_roll에서_칸_3이_뽑힌다()
    {
        // 준비: 칸 3만 가중치 5
        SetSlots(CreateTableWithWeights(0, 0, 0, 5, 0, 0));

        // 실행·확인: 0~4 모두 칸 3
        for (int roll = 0; roll < 5; roll++)
        {
            Assert.That(_table.PickIndex(roll), Is.EqualTo(3), $"roll {roll}");
        }
    }

    [TestCase(-1)]
    [TestCase(100)]
    public void roll이_0보다_작거나_가중치_합_이상이면_예외가_난다(int roll)
    {
        // 준비: 첫 값 (가중치 합 100)
        SetSlots(CreateFirstTable());

        // 실행·확인: 범위 밖 roll은 예외
        Assert.Throws<System.ArgumentOutOfRangeException>(() => _table.PickIndex(roll));
    }

    // 기획 첫 값: 모두 젬, 갯수 1·2·3·5·10·30, 가중치 30/25/20/15/8/2
    private static List<RouletteSlot> CreateFirstTable()
    {
        return CreateTableWithWeights(30, 25, 20, 15, 8, 2);
    }

    // 갯수는 첫 값 그대로, 가중치만 바꾼 6칸을 만든다.
    private static List<RouletteSlot> CreateTableWithWeights(params int[] weights)
    {
        int[] amounts = { 1, 2, 3, 5, 10, 30 };
        List<RouletteSlot> slots = new List<RouletteSlot>();
        for (int i = 0; i < amounts.Length; i++)
        {
            slots.Add(new RouletteSlot(CurrencyType.Gem, amounts[i], weights[i]));
        }

        return slots;
    }

    // 칸 표의 비공개 목록을 리플렉션으로 바꾼다.
    private void SetSlots(List<RouletteSlot> slots)
    {
        FieldInfo field = typeof(RouletteTableSO).GetField("_slots", BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(_table, slots);
    }
}
