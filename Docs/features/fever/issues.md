# 피버 모드 이슈 분해

`prd.md`를 수직 슬라이싱 원칙으로 나눈 이슈 목록이다. 이슈 하나는 도메인부터 화면까지 한 줄로 관통하는 작은 기능이며, 이슈 하나만 끝내도 Play에서 보여 줄 수 있는 동작이 있다. 이슈는 앞 이슈의 결과를 쓰는 순서로 놓았다.

## 읽는 법

- 완료 조건은 Given-When-Then 형식이다.
- **EditMode 테스트로 확인**: `Assets/01_Script/Tests/Editor/Fever`의 EditMode 테스트로 확인한다.
- **Play로 확인**: EditMode 테스트로 확인할 수 없어 Unity Editor에서 Play로 확인한다.
- 모든 이슈는 공통으로 Unity Console에 컴파일 오류가 없고, 기존 EditMode 테스트가 모두 통과해야 끝난다.
- 피버는 저장하지 않으므로(ADR-7) PlayerPrefs를 건드리는 테스트는 없다.

## 순서 한눈에 보기

| 순서 | 이슈 | 화면에서 보여 줄 수 있는 동작 | 앞 이슈에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 카피바라를 누르면 피버 게이지가 찬다 | 직접 누를 때마다 `Fill`과 `Percent`(내림)가 오르고, 오리 타격으로는 오르지 않는다 | — |
| 2 | 30번 누르면 피버가 시작되고 대미지가 두 배가 된다 | 30번째 클릭 뒤 `Banner`·「MAX!」·피버 그림이 보이고, 그 뒤 타격의 골드와 플로터 숫자가 두 배다 | `Fever`, `FeverManager`, `UI_FeverGauge`, 게이지 채우기 |
| 3 | 10초 뒤 피버가 끝나고 게이지가 빈다 | 피버 동안 게이지가 10초에 걸쳐 줄어들고, 끝나면 원래 모습과 「0%」로 돌아와 다시 채울 수 있다 | 피버 시작, 대미지 배율, 피버 화면 |

---

## 이슈 1. 카피바라를 누르면 피버 게이지가 찬다

### 설명

카피바라를 직접 누를 때마다 HUD 아래 `UI_FeverGauge`의 `Fill`이 차고 `Percent` 글자가 오른다. 오리 타격으로는 게이지가 오르지 않는다. 이 이슈에서는 피버가 아직 시작되지 않는다. 게이지는 필요 클릭 수에서 멈추고 그 뒤 클릭은 세지 않는다. 진행은 메모리에만 있어서 GameScene을 다시 열면 0부터 시작한다.

- **만드는 것**
  - `4.Domain`: `FeverSpec`(`[Serializable]`, `RequiredClicks`, `Duration`), `FeverSpecSO`, `IReadOnlyFever`, `Fever`(생성자 검증, `GaugeCount`, `GaugePercent`, `GaugeRatio`, `TryAddClick`의 게이지 올리기)
  - `3.Manager`: `FeverManager`(`Fever` 생성, `AddClick`, `OnGaugeChanged`)
  - 인게임: `Capybara.Hit`에서 골드 지급과 피드백 재생 뒤 `ClickType.Manual`이면 `FeverManager.Instance.AddClick()`을 부른다
  - `UI/Fever`: `UI_FeverGauge`(`Start`에서 처음 값을 그리고 `OnGaugeChanged`를 구독함. `Fill.fillAmount`와 `Percent` 글자를 바꿈. `OnDestroy`에서 해제)
  - `Assets/07_Data`: `FeverSpec` 에셋(`RequiredClicks = 30`, `Duration = 10`)
  - 씬·프리팹 (사람이 Unity Editor에서)
    - `--- Manager ---` 아래에 `FeverManager` 오브젝트를 만들고 `FeverSpec` 에셋을 연결한다
    - `UI_FeverGauge` 프리팹 루트에 `UI_FeverGauge` 스크립트를 붙이고 `Fill`, `Percent`, `Banner`를 Inspector에서 연결한다
    - GameScene의 HUD 아래 `UI_FeverGauge` 인스턴스를 확인한다(지금 커밋하지 않은 씬 변경에 들어 있음)
- **이번에 하지 않는 것:** 피버 시작, 대미지 배율, `Banner`·「MAX!」·피버 그림, 시간 흐름
- **관련:** S1, S4, U1, ADR-1, ADR-2, ADR-4, ADR-7, ADR-10, ADR-11

### 완료 조건

**EditMode 테스트로 확인**
- Given 필요 클릭 수 30·피버 시간 10인 `FeverSpec`일 때, When `Fever`를 만들면, Then `GaugeCount`는 0이고 `IsFever`는 `false`다.
- Given 필요 클릭 수가 0인 `FeverSpec`일 때, When `Fever`를 만들면, Then 예외가 난다.
- Given 피버 시간이 0인 `FeverSpec`일 때, When `Fever`를 만들면, Then 예외가 난다.
- Given 피버 시간이 -1인 `FeverSpec`일 때, When `Fever`를 만들면, Then 예외가 난다.
- Given 게이지 0일 때, When `TryAddClick`을 1번 하면, Then `GaugeCount`는 1이다.
- Given 게이지 0일 때, When `TryAddClick`을 29번 하면, Then `GaugeCount`는 29이고 `IsFever`는 `false`다.
- Given 게이지 0일 때, Then `GaugePercent`는 0이다.
- Given 게이지 1일 때, Then `GaugePercent`는 3이다.
- Given 게이지 29일 때, Then `GaugePercent`는 96이다.
- Given 게이지 15일 때, Then `GaugeRatio`는 0.5다.

**Play로 확인**
- Given GameScene에 막 들어왔을 때, Then `Fill`은 비어 있고 `Percent`는 「0%」다.
- Given 게이지 0일 때, When 카피바라를 1번 누르면, Then `Percent`가 「3%」가 되고 `Fill`이 조금 찬다.
- Given 게이지 0일 때, When 카피바라를 누르지 않고 오리가 5번 때리게 두면, Then `Percent`는 「0%」 그대로다.
- Given 게이지 0일 때, When 카피바라 밖을 누르면, Then `Percent`는 「0%」 그대로다.
- Given 게이지 10일 때, When GameScene을 다시 열면, Then `Percent`는 「0%」다.

---

## 이슈 2. 30번 누르면 피버가 시작되고 대미지가 두 배가 된다

### 설명

30번째 클릭으로 게이지가 가득 차면 피버가 시작된다. `Banner`(「FEVER MODE」)가 켜지고, `Fill` 그림이 `FeverGaugeFill_Fever`로 바뀌고 `Percent`가 「MAX!」가 된다. 피버 동안 플레이어 클릭과 오리 타격의 대미지(골드, 플로터 숫자)가 두 배다. 30번째 클릭은 한 배다. 이 이슈에서는 시간이 흐르지 않아 피버가 끝나지 않고, GameScene을 다시 열어야 0부터 시작한다.

- **만드는 것**
  - `4.Domain`: `Fever.TryAddClick`이 필요 클릭 수에 닿으면 피버를 시작하고 `true`를 돌려주게 함. 피버 중에는 게이지를 바꾸지 않고 `false`를 돌려줌. `IsFever`, `DamageMultiplier`
  - `3.Manager`: `FeverManager.DamageMultiplier`, `OnFeverStarted(float)`. `AddClick`에서 시작이면 `OnFeverStarted`를 내고, 바뀐 게 없으면 이벤트를 내지 않음
  - 인게임: `Capybara.Hit` 첫머리에서 `damage *= FeverManager.Instance.DamageMultiplier`
  - `UI/Fever`: `UI_FeverGauge`가 `OnFeverStarted`를 받으면 `Fill` 그림을 `FeverGaugeFill_Fever`로, 채움을 1로, `Percent`를 「MAX!」로 바꾸고 `Banner`를 켬
  - 씬·프리팹 (사람이 Unity Editor에서): `UI_FeverGauge` 스크립트에 `Main_FeverGaugeFill`, `FeverGaugeFill_Fever` 스프라이트를 Inspector에서 연결한다
- **이번에 하지 않는 것:** 시간 흐름과 피버 끝, 게이지가 줄어드는 트윈, 원래 모습으로 되돌리기
- **관련:** S1, S2, S5, U2, U3, ADR-1, ADR-3, ADR-5, ADR-9

### 완료 조건

**EditMode 테스트로 확인**
- Given 게이지 29일 때, When `TryAddClick`을 하면, Then `true`를 돌려주고 `IsFever`는 `true`다.
- Given 게이지 28일 때, When `TryAddClick`을 하면, Then `false`를 돌려주고 `IsFever`는 `false`다.
- Given 게이지 0이고 피버가 아닐 때, Then `DamageMultiplier`는 1이다.
- Given 게이지 29이고 피버가 아닐 때, Then `DamageMultiplier`는 1이다(30번째 클릭은 이 값으로 계산된다).
- Given 30번 눌러 피버가 시작됐을 때, Then `DamageMultiplier`는 2다.
- Given 피버 중이고 게이지 30일 때, When `TryAddClick`을 5번 하면, Then 모두 `false`를 돌려주고 `GaugeCount`는 30, `IsFever`는 `true` 그대로다.

**Play로 확인**
- Given 게이지 29일 때, When 카피바라를 1번 누르면, Then 그 클릭의 플로터 숫자는 `ClickPower`와 같고, 그 뒤 `Banner`가 켜지고 `Percent`가 「MAX!」, `Fill`이 `FeverGaugeFill_Fever`로 가득 찬다.
- Given 피버 중이고 `ClickPower`가 1일 때, When 카피바라를 1번 누르면, Then 플로터 숫자는 2이고 골드가 2 오른다.
- Given 피버 중이고 `AutoPower`가 1일 때, When 오리가 1번 때리면, Then 플로터 숫자는 2이고 골드가 2 오른다.
- Given 피버 중일 때, When 카피바라를 여러 번 누르면, Then `Percent`는 「MAX!」 그대로다.

---

## 이슈 3. 10초 뒤 피버가 끝나고 게이지가 빈다

### 설명

피버가 시작되면 게이지가 남은 시간에 맞춰 10초 동안 1에서 0으로 줄어든다. 게임 시간으로 10초가 지나면 피버가 끝나고, `Banner`가 꺼지고, `Fill`은 원래 그림으로 비고 `Percent`는 「0%」로 돌아온다. 그 뒤로는 대미지가 한 배이고 게이지를 다시 채울 수 있다. 이 이슈로 피버가 한 바퀴 돈다.

- **만드는 것**
  - `4.Domain`: `Fever.RemainingTime`, `Fever.Tick(float deltaTime)`. 피버 중에만 남은 시간을 줄이고, 0 이하가 되면 피버를 끝내고 게이지를 0으로 하고 `true`를 돌려줌. 넘친 시간은 버림
  - `3.Manager`: `FeverManager.Update`에서 피버 중일 때만 `Tick(Time.deltaTime)`을 부르고 `true`면 `OnFeverEnded`를 냄. `OnFeverStarted`에 `Duration`을 담음
  - `UI/Fever`: `UI_FeverGauge`가 `OnFeverStarted(duration)`에서 DOTween으로 `Fill.fillAmount`를 1→0으로 `duration` 동안 줄임. `OnFeverEnded`에서 트윈을 멈추고 `Main_FeverGaugeFill`, 채움 0, 「0%」로 되돌리고 `Banner`를 끔. `OnDestroy`에서 트윈을 멈춤
- **이번에 하지 않는 것:** 저장, 백그라운드에서 시간 흐르기(4.1 Out of Scope)
- **관련:** S3, S5, U4, U5, ADR-5, ADR-6, ADR-8

### 완료 조건

**EditMode 테스트로 확인**
- Given 피버가 막 시작됐을 때, Then `RemainingTime`은 10이다.
- Given 피버가 막 시작됐을 때, When `Tick(9.9)`를 하면, Then `false`를 돌려주고 `IsFever`는 `true`다.
- Given 피버가 막 시작됐을 때, When `Tick(5)`를 두 번 하면, Then 두 번째가 `true`를 돌려주고 `IsFever`는 `false`, `GaugeCount`는 0, `DamageMultiplier`는 1이다.
- Given 피버가 막 시작됐을 때, When `Tick(15)`를 하면, Then `true`를 돌려주고 `GaugeCount`는 0이다.
- Given `Tick(15)`로 피버가 끝났을 때, When `Tick(1)`을 하면, Then `false`를 돌려주고 `GaugeCount`는 0 그대로다(넘친 시간이 넘어가지 않는다).
- Given 피버가 아니고 게이지 12일 때, When `Tick(3)`을 하면, Then `false`를 돌려주고 `GaugeCount`는 12 그대로다.
- Given 피버가 끝난 뒤일 때, When `TryAddClick`을 1번 하면, Then `GaugeCount`는 1이다.

**Play로 확인**
- Given 피버가 막 시작됐을 때, When 지켜보면, Then `Fill`이 약 10초에 걸쳐 가득 참에서 빈 상태로 줄어든다.
- Given 피버가 시작되고 10초가 지났을 때, Then `Banner`가 꺼지고, `Fill`은 `Main_FeverGaugeFill`로 비어 있고, `Percent`는 「0%」다.
- Given 피버가 끝난 뒤 `ClickPower`가 1일 때, When 카피바라를 1번 누르면, Then 플로터 숫자는 1이고 `Percent`는 「3%」다.
- Given 피버가 끝난 뒤일 때, When 다시 30번 누르면, Then 피버가 다시 시작된다.
- Given 피버 중일 때, When GameScene을 떠나면(로그아웃 등으로 씬이 바뀌면), Then Console에 트윈이나 이벤트 관련 오류가 없다.

---

## 성공 기준과 이슈의 연결

| 성공 기준 | 이슈 |
| --- | --- |
| S1. 30번이면 시작, 오리·피버 중 클릭은 게이지를 바꾸지 않음 | 1, 2 |
| S2. 피버 중 Manual·Auto ×2, 30번째 클릭은 ×1 | 2 |
| S3. 게임 시간 10초 뒤 끝나고 게이지 0 | 3 |
| S4. 채우는 동안 `Fill`·`Percent`(내림)가 바로 바뀜 | 1 |
| S5. 피버 그림·「MAX!」·`Banner`·줄어드는 게이지, 끝나면 복귀 | 2, 3 |
| S6. 테스트할 경계를 다룬 EditMode 테스트 통과, Console 오류 없음 | 1, 2, 3 |
