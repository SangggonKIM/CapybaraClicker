# 이슈 1. 카피바라를 누르면 피버 게이지가 찬다

`issues.md`의 이슈 1을 구현하기 전에 정한 시그니처와 테스트 시나리오다. 규칙과 수치는 `spec-fixed.md`가 기준이다.

## 1. 시그니처

### 1.1 파일

| 파일 자리 | 타입 | 하는 일 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Fever/4.Domain/FeverSpec.cs` | `[Serializable] class` | 필요 클릭 수와 피버 시간 기획 값을 담는다 |
| `Assets/01_Script/Outgame/Fever/4.Domain/FeverSpecSO.cs` | `ScriptableObject` | `FeverSpec` 하나를 들고 있는 에셋 |
| `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs` | `interface` | 피버 상태를 읽기만 하는 약속 |
| `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs` | `class` | 기획 값을 검증하고 게이지를 올리는 엔티티 |
| `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs` | `SingletonBehaviour<FeverManager>` | `Fever`를 만들어 들고 클릭을 넘기고 이벤트로 알린다 |
| `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` | `MonoBehaviour` | `Fill`과 `Percent`를 게이지에 맞게 그린다 |
| `Assets/01_Script/Ingame/Capybara/Capybara.cs` | 기존 `MonoBehaviour` 수정 | `Hit`의 끝에서 `Manual`이면 `AddClick()`을 부른다 |
| `Assets/07_Data/FeverSpec.asset` | 에셋 (사람이 Unity Editor에서) | `RequiredClicks = 30`, `Duration = 10` |

### 1.2 멤버

```csharp
// 4.Domain/FeverSpec.cs
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _requiredClicks;
    [SerializeField] private float _duration;

    public int RequiredClicks { get; }   // => _requiredClicks. 피버가 시작되는 클릭 수
    public float Duration { get; }       // => _duration. 피버 시간(초)
}
```

```csharp
// 4.Domain/FeverSpecSO.cs
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private FeverSpec _spec = new FeverSpec();

    public FeverSpec Spec { get; }   // => _spec
}
```

```csharp
// 4.Domain/IReadOnlyFever.cs
public interface IReadOnlyFever
{
    int GaugeCount { get; }     // 피버가 아닐 때 누른 플레이어 클릭 수
    int GaugePercent { get; }   // GaugeCount * 100 / RequiredClicks (정수 나눗셈, 내림)
    float GaugeRatio { get; }   // GaugeCount / RequiredClicks
    bool IsFever { get; }       // 피버 중인지
}
```

```csharp
// 4.Domain/Fever.cs
public class Fever : IReadOnlyFever
{
    public int GaugeCount { get; private set; }
    public int GaugePercent { get; }    // => GaugeCount * 100 / spec.RequiredClicks
    public float GaugeRatio { get; }    // => (float)GaugeCount / spec.RequiredClicks
    public bool IsFever { get; private set; }

    // 기획 값을 검사하고 게이지 0, 피버 아님으로 시작한다
    public Fever(FeverSpec spec);

    // 게이지를 1 올린다. 이슈 1에서는 피버를 시작하지 않으므로 늘 false를 돌려준다(시작은 이슈 2)
    public bool TryAddClick();
}
```

```csharp
// 3.Manager/FeverManager.cs
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _spec;

    public IReadOnlyFever Fever { get; }   // => _fever

    // 게이지가 바뀌면 바뀐 피버 상태를 담아 알린다
    public event Action<IReadOnlyFever> OnGaugeChanged;

    protected override void Awake();   // base.Awake() → _spec 확인 → Fever 생성

    // 플레이어 클릭 하나를 게이지에 넣고, 게이지가 바뀌었으면 OnGaugeChanged를 낸다
    public void AddClick();
}
```

```csharp
// UI/Fever/UI_FeverGauge.cs
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;               // Fill. fillAmount = GaugeRatio
    [SerializeField] private TextMeshProUGUI _percent;  // Percent. "{GaugePercent}%"
    [SerializeField] private GameObject _banner;        // Banner. 이슈 2에서 켜고 끈다. 이슈 1에서는 연결만 한다

    private void Start();                          // 처음 값 그리기 → OnGaugeChanged 구독
    private void OnDestroy();                      // Instance가 null이 아닐 때만 구독 해제
    private void HandleGaugeChanged(IReadOnlyFever fever);   // Fill 채움과 Percent 글자 갱신
}
```

```csharp
// Ingame/Capybara/Capybara.cs (기존 Hit에 한 단계 추가)
public void Hit(double damage, Vector2 hitPosition, ClickType clickType);
// 골드 지급과 피드백 재생 뒤, clickType == ClickType.Manual이면 FeverManager.Instance.AddClick()
```

### 1.3 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `Fever` 생성자 | `spec`이 null | `ArgumentNullException` |
| `Fever` 생성자 | `RequiredClicks`가 0 이하(0, -1 등) | `ArgumentOutOfRangeException` |
| `Fever` 생성자 | `Duration`이 0 이하(0, -1) 또는 NaN | `ArgumentOutOfRangeException` |
| `FeverManager.Awake` | `_spec`이 연결되지 않음 | `InvalidOperationException` |
| `FeverManager.AddClick` | 게이지가 바뀌지 않음 | 이벤트를 내지 않는다 |

`FeverManager`, `UI_FeverGauge`, `Capybara`의 실패는 Inspector 연결 실수를 Play 시작 때 드러내기 위한 것이다. EditMode 테스트 시나리오는 `4.Domain`의 `Fever`와 `FeverSpecSO`만 다룬다.

### 1.4 정한 것

- `IReadOnlyFever`에는 이슈 1에서 쓰는 네 멤버(`GaugeCount`, `GaugePercent`, `GaugeRatio`, `IsFever`)만 둔다. `DamageMultiplier`(이슈 2)와 `RemainingTime`(이슈 3)은 그 이슈에서 더한다.
- `TryAddClick`은 ADR-1의 최종 모양(`bool`)으로 정한다. 이슈 1에서는 피버를 시작하지 않으므로 `false`만 돌려주고, 필요 클릭 수에 닿는 클릭의 동작(시작, `true`)은 이슈 2에서 정한다. 그래서 이슈 1의 시나리오는 29번까지만 다룬다.
- `FeverSpec`은 `UpgradeSpec`처럼 생성자 없이 Inspector 필드로 채운다. 테스트는 `UpgradeTests.CreateSpec`처럼 리플렉션으로 필드를 채운다.
- 기획 값 검사는 `Upgrade` 생성자처럼 "맞는 조건"의 부정(`!(Duration > 0f)`)으로 해서 NaN도 거른다. 무한대는 `spec-fixed.md`에 없으므로 따로 거르지 않는다.
- `FeverManager.Awake`의 `_spec` 확인은 `UI_AttendancePopup.Start`의 연결 확인(`InvalidOperationException`)을 따른다. 이메일은 읽지 않는다(ADR-11).

## 2. 테스트 시나리오

테스트에서 `FeverSpec`의 비공개 필드와 `FeverSpecSO._spec`은 `UpgradeTests.CreateSpec`처럼 리플렉션으로 채우고, SO는 `ScriptableObject.CreateInstance`로 만든다. 기본 기획 값은 필요 클릭 수 30, 피버 시간 10이다. 테스트는 `Assets/01_Script/Tests/Editor/Fever`에 둔다. 피버는 저장하지 않으므로 PlayerPrefs를 건드리지 않는다.

### 2.1 정상

- [x] [정상] `Fever` 생성자 — 필요 클릭 수 30, 피버 시간 10인 `FeverSpec`으로 만들면 `GaugeCount`는 0이다
- [x] [정상] `Fever` 생성자 — 필요 클릭 수 30, 피버 시간 10인 `FeverSpec`으로 만들면 `IsFever`는 `false`다
- [x] [정상] `Fever.TryAddClick` — 게이지 0에서 1번 하면 `GaugeCount`는 1이다
- [x] [정상] `Fever.TryAddClick` — 게이지 0에서 29번 하면 `GaugeCount`는 29다
- [x] [정상] `Fever.TryAddClick` — 게이지 0에서 29번 하면 `IsFever`는 `false`다
- [x] [정상] `Fever.GaugePercent` — 게이지 0이면 0이다
- [x] [정상] `Fever.GaugePercent` — 게이지 1이면 3이다(3.33…을 내림)
- [x] [정상] `Fever.GaugePercent` — 게이지 29이면 96이다(96.66…을 내림)
- [x] [정상] `Fever.GaugePercent` — 게이지 15이면 50이다
- [x] [정상] `Fever.GaugeRatio` — 게이지 15이면 0.5다
- [x] [정상] `FeverSpecSO.Spec` — 필요 클릭 수 30, 피버 시간 10을 넣은 에셋은 그 값을 돌려준다

### 2.2 경계

- [x] [경계] `Fever` 생성자 — 필요 클릭 수가 1(허용되는 가장 작은 값)이면 예외 없이 만들어지고 `GaugeCount`는 0이다
- [x] [경계] `Fever` 생성자 — 피버 시간이 0.01(0보다 큰 가장 작은 쪽의 값)이면 예외 없이 만들어진다
- [x] [경계] `Fever.GaugeRatio` — 게이지 0이면 0이다
- [x] [경계] `Fever.GaugeRatio` — 게이지 29이면 29/30(약 0.9667)이고 1보다 작다
- [x] [경계] `Fever.TryAddClick` — 게이지 28에서 29번째 클릭을 하면 `false`를 돌려주고 `GaugeCount`는 29다

### 2.3 예외

- [x] [예외] `Fever` 생성자 — `spec`이 null이면 `ArgumentNullException`이 난다
- [x] [예외] `Fever` 생성자 — 필요 클릭 수가 0이면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `Fever` 생성자 — 필요 클릭 수가 -1이면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `Fever` 생성자 — 피버 시간이 0이면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `Fever` 생성자 — 피버 시간이 -1이면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `Fever` 생성자 — 피버 시간이 `float.NaN`이면 `ArgumentOutOfRangeException`이 난다

## 3. 완료 조건 대조

| 완료 조건 (EditMode 테스트로 확인) | 다루는 시나리오 |
| --- | --- |
| 필요 클릭 수 30·피버 시간 10인 `FeverSpec`으로 `Fever`를 만들면 `GaugeCount`는 0이고 `IsFever`는 `false`다 | 2.1 `Fever` 생성자 `GaugeCount` 0, `IsFever` `false` |
| 필요 클릭 수가 0인 `FeverSpec`으로 만들면 예외가 난다 | 2.3 필요 클릭 수 0 |
| 피버 시간이 0인 `FeverSpec`으로 만들면 예외가 난다 | 2.3 피버 시간 0 |
| 피버 시간이 -1인 `FeverSpec`으로 만들면 예외가 난다 | 2.3 피버 시간 -1 |
| 게이지 0에서 `TryAddClick`을 1번 하면 `GaugeCount`는 1이다 | 2.1 `TryAddClick` 1번 |
| 게이지 0에서 `TryAddClick`을 29번 하면 `GaugeCount`는 29이고 `IsFever`는 `false`다 | 2.1 `TryAddClick` 29번 `GaugeCount`, `IsFever` |
| 게이지 0이면 `GaugePercent`는 0이다 | 2.1 `GaugePercent` 0 |
| 게이지 1이면 `GaugePercent`는 3이다 | 2.1 `GaugePercent` 1 |
| 게이지 29이면 `GaugePercent`는 96이다 | 2.1 `GaugePercent` 29 |
| 게이지 15이면 `GaugeRatio`는 0.5다 | 2.1 `GaugeRatio` 15 |
| 완료 조건 밖에서 더한 시나리오 | 2.1 `GaugePercent` 15, 2.1 `FeverSpecSO.Spec`, 2.2 필요 클릭 수 1·피버 시간 0.01, 2.2 `GaugeRatio` 0·29, 2.2 `TryAddClick` 29번째 `false`, 2.3 `spec` null·필요 클릭 수 -1·피버 시간 NaN |

## 4. Play로 확인

- [ ] Given GameScene에 막 들어왔을 때, Then `Fill`은 비어 있고 `Percent`는 「0%」다.
- [ ] Given 게이지 0일 때, When 카피바라를 1번 누르면, Then `Percent`가 「3%」가 되고 `Fill`이 조금 찬다.
- [ ] Given 게이지 0일 때, When 카피바라를 누르지 않고 오리가 5번 때리게 두면, Then `Percent`는 「0%」 그대로다.
- [ ] Given 게이지 0일 때, When 카피바라 밖을 누르면, Then `Percent`는 「0%」 그대로다.
- [ ] Given 게이지 10일 때, When GameScene을 다시 열면, Then `Percent`는 「0%」다.
