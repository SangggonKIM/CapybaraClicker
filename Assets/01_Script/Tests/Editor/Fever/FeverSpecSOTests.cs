using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// 피버 기획 에셋이 넣은 값을 그대로 돌려주는지 확인하는 테스트.
public class FeverSpecSOTests
{
    private FeverSpecSO _so;

    [SetUp]
    public void SetUp()
    {
        // 테스트마다 새 기획 에셋을 만든다.
        _so = ScriptableObject.CreateInstance<FeverSpecSO>();
    }

    [TearDown]
    public void TearDown()
    {
        // 만든 기획 에셋을 지운다.
        Object.DestroyImmediate(_so);
    }

    [Test]
    public void 필요_클릭_수_30_피버_시간_10을_넣으면_그_값을_돌려준다()
    {
        // 준비: 값을 채운 FeverSpec을 에셋의 _spec 필드에 넣는다.
        FeverSpec spec = new FeverSpec();
        SetField(spec, "_requiredClicks", 30);
        SetField(spec, "_duration", 10f);
        typeof(FeverSpecSO).GetField("_spec", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(_so, spec);

        // 실행·확인: 넣은 값이 그대로 나와야 한다.
        Assert.That(_so.Spec.RequiredClicks, Is.EqualTo(30));
        Assert.That(_so.Spec.Duration, Is.EqualTo(10f));
    }

    private static void SetField(FeverSpec spec, string fieldName, object value)
    {
        // 비공개 필드를 이름으로 찾아 값을 넣는다.
        FieldInfo field = typeof(FeverSpec).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(spec, value);
    }
}
