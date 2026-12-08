# 이슈 3. 10초 뒤 피버가 끝나고 게이지가 빈다

`issues.md`의 이슈 3을 구현하기 전에 정한 시그니처와 테스트 시나리오다. 규칙과 수치는 `spec-fixed.md`가 기준이다. 앞 이슈에서 정한 이름(`Fever`, `IReadOnlyFever`, `FeverManager`, `UI_FeverGauge`, `OnGaugeChanged`, `OnFeverStarted`, `TryAddClick`, `DamageMultiplier`)은 그대로 쓰고 다시 정하지 않는다.

## 1. 시그니처

### 1.1 파일

| 파일 자리 | 타입 | 하는 일 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs` | 기존 `interface` 수정 | `RemainingTime`을 읽기 멤버로 더한다 |
| `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs` | 기존 `class` 수정 | `RemainingTime`, `Tick`을 더하고 `TryAddClick`이 피버를 시작할 때 남은 시간을 피버 시간으로 채운다 |
| `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs` | 기존 `SingletonBehaviour<FeverManager>` 수정 | `Update`, `OnFeverEnded`를 더한다 |
| `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` | 기존 `MonoBehaviour` 수정 | 시작 때 DOTween으로 줄이고, 끝나면 원래 모습으로 되돌린다 |

### 1.2 멤버

```csharp
// 4.Domain/IReadOnlyFever.cs (한 멤버 추가)
public interface IReadOnlyFever
{
    // 이슈 1, 2의 멤버는 그대로

    float RemainingTime { get; }   // 피버 중이면 남은 게임 시간(초), 아니면 0
}
```

```csharp
// 4.Domain/Fever.cs (더하거나 바뀌는 멤버)
public class Fever : IReadOnlyFever
{
    public float RemainingTime { get; private set; }

    // TryAddClick: 피버를 시작할 때 RemainingTime을 FeverSpec.Duration으로 채운다

    // 피버 중일 때만 RemainingTime을 deltaTime만큼 줄인다
    // 0 이하가 되면 피버를 끝내고 GaugeCount와 RemainingTime을 0으로 하고 true를 돌려준다 (넘친 시간은 버린다)
    // 피버가 아니면 아무것도 바꾸지 않고 false
    public bool Tick(float deltaTime);
}
```

```csharp
// 3.Manager/FeverManager.cs (더하거나 바뀌는 멤버)
public class FeverManager : SingletonBehaviour<FeverManager>
{
    // 피버가 끝나면 알린다
    public event Action OnFeverEnded;

    // 피버 중일 때만 _fever.Tick(Time.deltaTime)을 부르고 true면 OnFeverEnded를 낸다
    private void Update();
}
```

```csharp
// UI/Fever/UI_FeverGauge.cs (더하거나 바뀌는 멤버)
public class UI_FeverGauge : MonoBehaviour
{
    private void HandleFeverStarted(float duration);   // 이슈 2 동작 + Fill.fillAmount를 1→0으로 duration 동안 DOTween으로 줄임
    private void HandleFeverEnded();   // 트윈 멈춤, Main_FeverGaugeFill, fillAmount 0, "0%", Banner 끔
    // Start에서 OnFeverEnded 구독, OnDestroy에서 트윈을 멈추고 Instance가 null이 아닐 때만 해제
}
```

### 1.3 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `Fever.Tick` | 피버가 아님 | `false`를 돌려주고 `GaugeCount`·`RemainingTime`·`IsFever`를 바꾸지 않는다 |
| `Fever.Tick` | 피버가 막 끝난 뒤(넘친 시간 포함) | `false`를 돌려주고 `GaugeCount`는 0 그대로다 |
| `Fever.Tick` | 남은 시간이 아직 0보다 큼 | `false` |

새 예외는 없다. `FeverManager`, `UI_FeverGauge`는 EditMode 테스트 시나리오에 넣지 않고 「Play로 확인」으로 본다.

### 1.4 정한 것

| 항목 | 정한 것 | 근거 |
| --- | --- | --- |
| `RemainingTime` 타입 | `float` | `FeverSpec.Duration`과 `Tick(float)`이 `float` |
| 피버가 아닐 때 `RemainingTime` | 0 | 상태 표(`prd.md`)의 "피버가 끝날 때까지 남은 시간", 끝나면 남은 시간이 없다 |
| `Tick`이 끝나는 조건 | 남은 시간이 0 이하 | `spec-fixed.md` 1.4 "흐른 시간의 합이 10초 이상" |
| `OnFeverEnded` 모양 | `event Action` | `prd.md` ADR-1 |
| `deltaTime` 음수·NaN | 다루지 않음 | `Time.deltaTime`은 음수가 되지 않고 문서에 규칙이 없다 |

## 2. 테스트 시나리오

테스트는 앞 이슈와 같이 `FeverTests`에 더하고 필요 클릭 수 30, 피버 시간 10인 기획 값을 쓴다. 피버는 저장하지 않으므로 PlayerPrefs를 건드리지 않는다.

### 2.1 정상

- [x] [정상] `Fever.RemainingTime` — 피버가 막 시작됐으면 10이다
- [x] [정상] `Fever.Tick` — 피버가 막 시작된 뒤 `Tick(9.9)`를 하면 `false`를 돌려준다
- [x] [정상] `Fever.Tick` — 피버가 막 시작된 뒤 `Tick(9.9)`를 하면 `IsFever`는 `true`다
- [x] [정상] `Fever.RemainingTime` — 피버가 막 시작된 뒤 `Tick(5)`를 하면 5다
- [x] [정상] `Fever.Tick` — 피버가 막 시작된 뒤 `Tick(5)`를 두 번 하면 두 번째가 `true`를 돌려준다
- [x] [정상] `Fever.IsFever` — 피버가 막 시작된 뒤 `Tick(5)`를 두 번 하면 `false`다
- [x] [정상] `Fever.GaugeCount` — 피버가 막 시작된 뒤 `Tick(5)`를 두 번 하면 0이다
- [x] [정상] `Fever.DamageMultiplier` — 피버가 막 시작된 뒤 `Tick(5)`를 두 번 하면 1이다
- [x] [정상] `Fever.TryAddClick` — `Tick(15)`로 피버가 끝난 뒤 1번 하면 `GaugeCount`는 1이다
- [x] [정상] `Fever.TryAddClick` — 피버가 끝난 뒤 30번 하면 `IsFever`는 `true`다(다시 시작)
- [x] [정상] `Fever.RemainingTime` — 피버가 끝난 뒤 30번 눌러 다시 시작되면 10이다

### 2.2 경계

- [x] [경계] `Fever.Tick` — 피버가 막 시작된 뒤 `Tick(5)`를 한 번 하면 `false`를 돌려준다
- [x] [경계] `Fever.Tick` — 피버가 막 시작된 뒤 `Tick(10)`을 하면 `true`를 돌려준다
- [x] [경계] `Fever.IsFever` — 피버가 막 시작된 뒤 `Tick(10)`을 하면 `false`다
- [x] [경계] `Fever.Tick` — 피버가 막 시작된 뒤 `Tick(15)`를 하면 `true`를 돌려준다
- [x] [경계] `Fever.GaugeCount` — 피버가 막 시작된 뒤 `Tick(15)`를 하면 0이다
- [x] [경계] `Fever.RemainingTime` — 피버가 막 시작된 뒤 `Tick(15)`를 하면 0이다(넘친 시간은 음수로 남지 않는다)
- [x] [경계] `Fever.Tick` — `Tick(15)`로 피버가 끝난 뒤 `Tick(1)`을 하면 `false`를 돌려준다
- [x] [경계] `Fever.GaugeCount` — `Tick(15)`로 피버가 끝난 뒤 `Tick(1)`을 하면 0 그대로다(넘친 시간이 넘어가지 않는다)

### 2.3 예외

- [x] [예외] `Fever.Tick` — 피버가 아니고 게이지 12에서 `Tick(3)`을 하면 `false`를 돌려준다
- [x] [예외] `Fever.GaugeCount` — 피버가 아니고 게이지 12에서 `Tick(3)`을 하면 12 그대로다
- [x] [예외] `Fever.IsFever` — 피버가 아니고 게이지 12에서 `Tick(3)`을 하면 `false` 그대로다
- [x] [예외] `Fever.RemainingTime` — 피버가 아니고 게이지 0에서 `Tick(3)`을 하면 0 그대로다

## 3. 완료 조건 대조

| 완료 조건 (EditMode 테스트로 확인) | 다루는 시나리오 |
| --- | --- |
| 피버가 막 시작됐을 때 `RemainingTime`은 10이다 | 2.1 `RemainingTime` 막 시작 10 |
| 막 시작됐을 때 `Tick(9.9)`를 하면 `false`, `IsFever` `true`다 | 2.1 `Tick(9.9)` `false`, `IsFever` `true` |
| `Tick(5)`를 두 번 하면 두 번째가 `true`, `IsFever` `false`, `GaugeCount` 0, `DamageMultiplier` 1이다 | 2.1 `Tick(5)` 두 번 `true`, `IsFever`, `GaugeCount`, `DamageMultiplier` |
| `Tick(15)`를 하면 `true`, `GaugeCount` 0이다 | 2.2 `Tick(15)` `true`, `GaugeCount` 0 |
| `Tick(15)`로 끝난 뒤 `Tick(1)`을 하면 `false`, `GaugeCount` 0 그대로다 | 2.2 끝난 뒤 `Tick(1)` `false`, `GaugeCount` 0 |
| 피버가 아니고 게이지 12일 때 `Tick(3)`을 하면 `false`, `GaugeCount` 12 그대로다 | 2.3 `Tick(3)` `false`, `GaugeCount` 12 |
| 피버가 끝난 뒤 `TryAddClick`을 1번 하면 `GaugeCount`는 1이다 | 2.1 끝난 뒤 `TryAddClick` 1 |
| 완료 조건 밖에서 더한 시나리오 | 2.1 `Tick(5)` 한 번 `RemainingTime` 5, 끝난 뒤 30번 다시 시작과 `RemainingTime` 10, 2.2 `Tick(5)` 한 번 `false`, `Tick(10)` 경계, `RemainingTime` 0(`Tick(15)`), 2.3 피버 아님 `IsFever`·`RemainingTime` |

## 4. Play로 확인

- [ ] Given 피버가 막 시작됐을 때, When 지켜보면, Then `Fill`이 약 10초에 걸쳐 가득 참에서 빈 상태로 줄어든다.
- [ ] Given 피버가 시작되고 10초가 지났을 때, Then `Banner`가 꺼지고, `Fill`은 `Main_FeverGaugeFill`로 비어 있고, `Percent`는 「0%」다.
- [ ] Given 피버가 끝난 뒤 `ClickPower`가 1일 때, When 카피바라를 1번 누르면, Then 플로터 숫자는 1이고 `Percent`는 「3%」다.
- [ ] Given 피버가 끝난 뒤일 때, When 다시 30번 누르면, Then 피버가 다시 시작된다.
- [ ] Given 피버 중일 때, When GameScene을 떠나면(로그아웃 등으로 씬이 바뀌면), Then Console에 트윈이나 이벤트 관련 오류가 없다.
