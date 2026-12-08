# 이슈 2. 30번 누르면 피버가 시작되고 대미지가 두 배가 된다

`issues.md`의 이슈 2를 구현하기 전에 정한 시그니처와 테스트 시나리오다. 규칙과 수치는 `spec-fixed.md`가 기준이다. 이슈 1에서 정한 이름(`Fever`, `IReadOnlyFever`, `FeverManager`, `UI_FeverGauge`, `OnGaugeChanged`)은 그대로 쓰고 다시 정하지 않는다.

## 1. 시그니처

### 1.1 파일

| 파일 자리 | 타입 | 하는 일 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs` | 기존 `interface` 수정 | `DamageMultiplier`를 읽기 멤버로 더한다 |
| `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs` | 기존 `class` 수정 | `TryAddClick`이 필요 클릭 수에 닿으면 피버를 시작하고, 피버 중에는 게이지를 바꾸지 않는다. `DamageMultiplier`를 더한다 |
| `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs` | 기존 `SingletonBehaviour<FeverManager>` 수정 | `DamageMultiplier`, `OnFeverStarted(float)`를 더하고 `AddClick`이 시작을 알린다 |
| `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` | 기존 `MonoBehaviour` 수정 | `OnFeverStarted`를 받으면 피버 그림, 채움 1, 「MAX!」, `Banner` 켜기로 바꾼다 |
| `Assets/01_Script/Ingame/Capybara/Capybara.cs` | 기존 `MonoBehaviour` 수정 | `Hit` 첫머리에서 `damage`에 배율을 곱한다 |

### 1.2 멤버

```csharp
// 4.Domain/IReadOnlyFever.cs (한 멤버 추가)
public interface IReadOnlyFever
{
    // 이슈 1의 GaugeCount, GaugePercent, GaugeRatio, IsFever는 그대로

    double DamageMultiplier { get; }   // 피버 중이면 2, 아니면 1
}
```

```csharp
// 4.Domain/Fever.cs (바뀌는 멤버만)
public class Fever : IReadOnlyFever
{
    private const double FeverDamageMultiplier = 2d;   // spec-fixed 1.2: 피버 중 배율

    public double DamageMultiplier { get; }   // => IsFever ? FeverDamageMultiplier : 1d

    // 피버가 아니면 게이지를 1 올리고, 필요 클릭 수에 닿으면 피버를 시작하고 true를 돌려준다
    // 피버 중이거나 닿지 않았으면 false (피버 중에는 GaugeCount를 바꾸지 않는다)
    public bool TryAddClick();
}
```

```csharp
// 3.Manager/FeverManager.cs (더하거나 바뀌는 멤버)
public class FeverManager : SingletonBehaviour<FeverManager>
{
    public double DamageMultiplier { get; }   // => _fever.DamageMultiplier

    // 피버가 시작되면 피버 시간(초)을 담아 알린다
    public event Action<float> OnFeverStarted;

    // TryAddClick이 true면 OnFeverStarted(Duration)을 내고, 게이지만 올랐으면 OnGaugeChanged를 낸다
    // 바뀐 게 없으면 어떤 이벤트도 내지 않는다
    public void AddClick();
}
```

```csharp
// UI/Fever/UI_FeverGauge.cs (더하거나 바뀌는 멤버)
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Sprite _normalFillSprite;   // Main_FeverGaugeFill
    [SerializeField] private Sprite _feverFillSprite;    // FeverGaugeFill_Fever

    private void HandleFeverStarted(float duration);   // Fill 그림 교체, fillAmount 1, Percent "MAX!", Banner 켬
    // Start에서 OnFeverStarted 구독, OnDestroy에서 Instance가 null이 아닐 때만 해제
}
```

```csharp
// Ingame/Capybara/Capybara.cs
public void Hit(double damage, Vector2 hitPosition, ClickType clickType);
// 첫머리에서 damage *= FeverManager.Instance.DamageMultiplier
```

### 1.3 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `Fever.TryAddClick` | 이미 피버 중 | `false`를 돌려주고 `GaugeCount`·`IsFever`를 바꾸지 않는다 |
| `Fever.TryAddClick` | 이번 클릭이 필요 클릭 수에 닿지 않음 | `false` |
| `FeverManager.AddClick` | 게이지도 피버도 바뀌지 않음 | 이벤트를 내지 않는다 |

새 예외는 없다. `FeverManager`, `UI_FeverGauge`, `Capybara`는 EditMode 테스트 시나리오에 넣지 않고 「Play로 확인」으로 본다.

### 1.4 정한 것

| 항목 | 정한 것 | 근거 |
| --- | --- | --- |
| `DamageMultiplier` 타입 | `double` | `prd.md` ADR-1(`FeverManager.DamageMultiplier`는 `double`)과 `Capybara.Hit`의 `damage`가 `double`이라 곱할 때 변환이 없다 |
| 배율 2의 자리 | `Fever`의 `private const`, 기획 값 SO에 넣지 않음 | `spec-fixed.md` 2.1의 기획 값 표에 배율이 없고 1.2에서 2로 고정했다 |
| 피버 시작 때의 `GaugeCount` | 필요 클릭 수(30) 그대로 | `issues.md` 이슈 2의 "피버 중이고 게이지 30일 때" |
| `IReadOnlyFever`에 더하는 것 | `DamageMultiplier`만 (`RemainingTime`은 이슈 3) | 이슈 1의 정한 것 |
| `OnFeverStarted` 인자 | `FeverSpec.Duration` | `prd.md` ADR-1 |

## 2. 테스트 시나리오

테스트는 이슈 1과 같이 `FeverTests`에 더하고 필요 클릭 수 30, 피버 시간 10인 기획 값을 쓴다. 피버는 저장하지 않으므로 PlayerPrefs를 건드리지 않는다.

### 2.1 정상

- [x] [정상] `Fever.TryAddClick` — 게이지 29에서 하면 `true`를 돌려준다
- [x] [정상] `Fever.TryAddClick` — 게이지 29에서 하면 `IsFever`는 `true`다
- [x] [정상] `Fever.TryAddClick` — 게이지 29에서 해서 피버가 시작되면 `GaugeCount`는 30이다
- [x] [정상] `Fever.DamageMultiplier` — 게이지 0이고 피버가 아니면 1이다
- [x] [정상] `Fever.DamageMultiplier` — 30번 눌러 피버가 시작되면 2다

### 2.2 경계

- [x] [경계] `Fever.TryAddClick` — 게이지 28에서 하면 `false`를 돌려준다 (이미 동작)
- [x] [경계] `Fever.TryAddClick` — 게이지 28에서 하면 `IsFever`는 `false`다 (이미 동작)
- [x] [경계] `Fever.DamageMultiplier` — 게이지 29이고 피버가 아니면 1이다(30번째 클릭은 이 값으로 계산된다)
- [x] [경계] `Fever.TryAddClick` — 필요 클릭 수가 1인 `Fever`에서 첫 클릭이면 `true`를 돌려주고 `IsFever`는 `true`다

### 2.3 예외

- [x] [예외] `Fever.TryAddClick` — 피버 중이고 게이지 30에서 5번 하면 모두 `false`를 돌려준다
- [x] [예외] `Fever.TryAddClick` — 피버 중이고 게이지 30에서 5번 하면 `GaugeCount`는 30 그대로다
- [x] [예외] `Fever.TryAddClick` — 피버 중이고 게이지 30에서 5번 하면 `IsFever`는 `true` 그대로다
- [x] [예외] `Fever.DamageMultiplier` — 피버 중에 `TryAddClick`을 5번 해도 2 그대로다

## 3. 완료 조건 대조

| 완료 조건 (EditMode 테스트로 확인) | 다루는 시나리오 |
| --- | --- |
| 게이지 29일 때 `TryAddClick`을 하면 `true`를 돌려주고 `IsFever`는 `true`다 | 2.1 `TryAddClick` 29에서 `true`, `IsFever` `true` |
| 게이지 28일 때 `TryAddClick`을 하면 `false`를 돌려주고 `IsFever`는 `false`다 | 2.2 `TryAddClick` 28에서 `false`, `IsFever` `false` |
| 게이지 0이고 피버가 아닐 때 `DamageMultiplier`는 1이다 | 2.1 `DamageMultiplier` 게이지 0 |
| 게이지 29이고 피버가 아닐 때 `DamageMultiplier`는 1이다 | 2.2 `DamageMultiplier` 게이지 29 |
| 30번 눌러 피버가 시작됐을 때 `DamageMultiplier`는 2다 | 2.1 `DamageMultiplier` 30번 |
| 피버 중이고 게이지 30일 때 `TryAddClick`을 5번 하면 모두 `false`, `GaugeCount` 30, `IsFever` `true` 그대로다 | 2.3 `TryAddClick` 5번 `false`, `GaugeCount`, `IsFever` |
| 완료 조건 밖에서 더한 시나리오 | 2.1 시작 때 `GaugeCount` 30, 2.2 필요 클릭 수 1, 2.3 피버 중 `DamageMultiplier` 2 그대로 |

## 4. Play로 확인

- [ ] Given 게이지 29일 때, When 카피바라를 1번 누르면, Then 그 클릭의 플로터 숫자는 `ClickPower`와 같고, 그 뒤 `Banner`가 켜지고 `Percent`가 「MAX!」, `Fill`이 `FeverGaugeFill_Fever`로 가득 찬다.
- [ ] Given 피버 중이고 `ClickPower`가 1일 때, When 카피바라를 1번 누르면, Then 플로터 숫자는 2이고 골드가 2 오른다.
- [ ] Given 피버 중이고 `AutoPower`가 1일 때, When 오리가 1번 때리면, Then 플로터 숫자는 2이고 골드가 2 오른다.
- [ ] Given 피버 중일 때, When 카피바라를 여러 번 누르면, Then `Percent`는 「MAX!」 그대로다.
