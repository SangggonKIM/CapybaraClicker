using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// 출석 보상 표가 7칸 규칙을 지키고 넣은 보상을 그대로 돌려주는지 확인하는 테스트.
public class AttendanceRewardTableSOTests
{
    private const double GoldAmount = 100d;
    private const double GemAmount = 5d;

    private AttendanceRewardTableSO _table;

    [SetUp]
    public void SetUp()
    {
        // 테스트마다 새 보상 표를 만든다.
        _table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
    }

    [TearDown]
    public void TearDown()
    {
        // 만든 보상 표를 지운다.
        Object.DestroyImmediate(_table);
    }

    [Test]
    public void 칸이_7개이면_예외_없이_끝난다()
    {
        // 준비: 7칸을 넣는다.
        SetRewards(CreateWeek());

        // 실행·확인: 검사하면 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => _table.Validate());
    }

    [Test]
    public void 일차_1_2_4_5는_100_골드_3_6_7은_5_젬으로_7칸을_넣으면_넣은_순서대로_7개를_돌려준다()
    {
        // 준비: 기획 값과 같은 7칸을 넣는다.
        List<AttendanceReward> week = CreateWeek();
        SetRewards(week);

        // 실행: 보상 목록을 읽는다.
        IReadOnlyList<AttendanceReward> rewards = _table.Rewards;

        // 확인: 넣은 순서대로 같은 7개여야 한다.
        Assert.That(rewards, Is.EqualTo(week));
    }

    [Test]
    public void 표의_3일차가_5_젬이면_3일차_보상을_Currency로_바꿀_때_CurrencyType_Gem_5다()
    {
        // 준비: 3일차가 5 젬인 7칸을 넣는다.
        SetRewards(CreateWeek());

        // 실행: 3일차(인덱스 2) 보상을 Currency로 바꾼다.
        Currency currency = _table.Rewards[2].ToCurrency();

        // 확인: 젬 5여야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, GemAmount)));
    }

    [Test]
    public void 칸이_6개이면_InvalidOperationException이_나고_메시지에_6이_들어_있다()
    {
        // 준비: 6칸을 넣는다.
        List<AttendanceReward> rewards = CreateWeek();
        rewards.RemoveAt(rewards.Count - 1);
        SetRewards(rewards);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => _table.Validate());

        // 확인: 메시지에 실제 칸 수가 적혀 있어야 한다.
        Assert.That(exception.Message, Does.Contain("6"));
    }

    [Test]
    public void 칸이_8개이면_InvalidOperationException이_나고_메시지에_8이_들어_있다()
    {
        // 준비: 8칸을 넣는다.
        List<AttendanceReward> rewards = CreateWeek();
        rewards.Add(CreateReward(CurrencyType.Gold, GoldAmount));
        SetRewards(rewards);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => _table.Validate());

        // 확인: 메시지에 실제 칸 수가 적혀 있어야 한다.
        Assert.That(exception.Message, Does.Contain("8"));
    }

    [Test]
    public void 칸이_0개인_빈_표이면_InvalidOperationException이_나고_메시지에_0이_들어_있다()
    {
        // 준비: 빈 목록을 넣는다.
        SetRewards(new List<AttendanceReward>());

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => _table.Validate());

        // 확인: 메시지에 실제 칸 수가 적혀 있어야 한다.
        Assert.That(exception.Message, Does.Contain("0"));
    }

    [Test]
    public void 보상_목록이_null이면_InvalidOperationException이_나고_메시지에_0이_들어_있다()
    {
        // 준비: 보상 목록을 null로 둔다.
        SetRewards(null);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => _table.Validate());

        // 확인: 0칸으로 보고 메시지에 0이 적혀 있어야 한다.
        Assert.That(exception.Message, Does.Contain("0"));
    }

    // 1·2·4·5일차 100 골드, 3·6·7일차 5 젬인 7칸을 만든다.
    private static List<AttendanceReward> CreateWeek()
    {
        return new List<AttendanceReward>
        {
            CreateReward(CurrencyType.Gold, GoldAmount),
            CreateReward(CurrencyType.Gold, GoldAmount),
            CreateReward(CurrencyType.Gem, GemAmount),
            CreateReward(CurrencyType.Gold, GoldAmount),
            CreateReward(CurrencyType.Gold, GoldAmount),
            CreateReward(CurrencyType.Gem, GemAmount),
            CreateReward(CurrencyType.Gem, GemAmount),
        };
    }

    // 테스트용 보상을 만든다. AttendanceReward는 Inspector 값만 있어 리플렉션으로 채운다.
    private static AttendanceReward CreateReward(CurrencyType type, double amount)
    {
        AttendanceReward reward = new AttendanceReward();
        SetField(reward, "_currencyType", type);
        SetField(reward, "_amount", amount);
        return reward;
    }

    // 보상 표의 비공개 목록을 리플렉션으로 바꾼다.
    private void SetRewards(List<AttendanceReward> rewards)
    {
        SetField(_table, "_rewards", rewards);
    }

    private static void SetField(object target, string fieldName, object value)
    {
        // 비공개 필드를 이름으로 찾아 값을 넣는다.
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}
