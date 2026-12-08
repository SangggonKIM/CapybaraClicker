# 피버 모드 PRD

`spec-fixed.md`(확정 스펙)를 바탕으로 한다. 세부 규칙과 수치는 `spec-fixed.md`가 기준이다.

## 1. 개요

### 1.1 무엇을 만드나

카피바라를 직접 30번 누르면 피버 게이지가 가득 차고, 10초 동안 피버 모드가 된다. 피버 동안에는 플레이어 클릭과 오리 자동 공격의 대미지(곧 얻는 골드)가 두 배가 된다. HUD 아래의 `UI_FeverGauge`가 채우는 동안에는 퍼센트를, 피버 동안에는 「MAX!」와 「FEVER MODE」 배너, 남은 시간만큼 줄어드는 게이지를 보여 준다.

### 1.2 왜 만드나

- 지금은 클릭 한 번의 보상이 늘 같아서, 계속 누르는 데 따로 보상이 없다. 연타에 짧고 또렷한 보상 구간을 주어 직접 누르는 손맛을 키운다.
- 피버 동안 오리 타격도 두 배가 되므로, 클릭 업그레이드와 자동 업그레이드 모두의 가치가 피버 구간에서 커진다.

### 1.3 성공 기준

| 번호 | 기준 | 확인 방법 |
| --- | --- | --- |
| S1 | 플레이어 클릭 30번이면 피버가 시작되고, 오리 타격과 피버 중 클릭은 게이지를 바꾸지 않는다 | EditMode 테스트 |
| S2 | 피버 중에는 Manual·Auto 타격의 대미지와 얻는 골드가 두 배이고, 게이지를 채운 30번째 클릭은 한 배다 | EditMode 테스트, Unity Editor에서 플레이 |
| S3 | 피버는 게임 시간 10초 뒤 끝나고 게이지가 0이 된다 | EditMode 테스트 |
| S4 | 채우는 동안 `Fill`과 `Percent`가 누른 수에 맞게(퍼센트는 내림) 바로 바뀐다 | EditMode 테스트, Unity Editor에서 플레이 |
| S5 | 피버 동안 `Fill` 그림이 `FeverGaugeFill_Fever`로 바뀌고 「MAX!」와 `Banner`가 보이며 게이지가 10초 동안 줄어들고, 끝나면 원래 모습으로 돌아온다 | Unity Editor에서 플레이 |
| S6 | `spec-fixed.md`의 테스트할 경계를 모두 다룬 EditMode 테스트가 통과하고, Unity Console에 컴파일 오류가 없다 | EditMode 테스트, Console |

## 2. 사용자 스토리

| 번호 | 누가 | 무엇을 하고 싶은가 | 왜 | 관련 성공 기준 |
| --- | --- | --- | --- | --- |
| U1 | 플레이어 | 카피바라를 누를수록 게이지가 차는 것을 보고 싶다 | 얼마나 더 누르면 피버가 오는지 알기 위해 | S1, S4 |
| U2 | 플레이어 | 게이지가 가득 차면 「FEVER MODE」 배너로 피버 시작을 알아채고 싶다 | 보상 구간이 시작된 것을 놓치지 않기 위해 | S1, S5 |
| U3 | 플레이어 | 피버 동안 골드를 두 배로 벌고 싶다 | 계속 누른 보상을 받기 위해 | S2 |
| U4 | 플레이어 | 피버가 얼마나 남았는지 게이지로 보고 싶다 | 남은 시간 동안 더 집중해서 누르기 위해 | S3, S5 |
| U5 | 플레이어 | 피버가 끝나면 빈 게이지부터 다시 채우고 싶다 | 피버를 여러 번 반복하기 위해 | S3, S5 |

## 3. 기술 결정 (ADR)

### ADR-1. 전체 구조: `Fever` 엔티티형

- **Context:** 피버는 클릭과 시간에 따라 바뀌는 상태(게이지 수, 피버 여부, 남은 시간)와 두 번의 전이(시작, 끝)를 가진다. 저장은 하지 않는다(ADR-7). `outgame.md`는 규칙의 본체를 `4.Domain`에 두고, 매니저는 상태를 들고 `event Action`으로 알리게 한다. 기존 도메인에는 값 객체 교체형(`Currency`, `AttendanceRecord`)과 엔티티형(`Upgrade`)이 있다.
- **Decision:**
  - `4.Domain`
    - `FeverSpec`(`[Serializable]`): `RequiredClicks`(`int`), `Duration`(`float`)
    - `FeverSpecSO`(ScriptableObject): `FeverSpec`을 하나 담음
    - `Fever`(class): `FeverSpec`을 받아 생성자에서 검증함(ADR-4). 상태는 `GaugeCount`, `IsFever`, `RemainingTime`이고 모두 `private set`임
      - 메서드: `bool TryAddClick()`은 이번 클릭으로 피버가 시작되면 `true`, `bool Tick(float deltaTime)`은 이번에 피버가 끝나면 `true`
      - 읽기 값: `DamageMultiplier`(2 또는 1), `GaugePercent`(`int`, 내림), `GaugeRatio`(`float`)
    - `IReadOnlyFever`: 바깥에 내보내는 읽기 전용 인터페이스
  - `3.Manager`
    - `FeverManager : SingletonBehaviour<FeverManager>`
      - `[SerializeField] private FeverSpecSO _spec`, `Awake`에서 `Fever`를 만듦
      - `public IReadOnlyFever Fever`, `public double DamageMultiplier`
      - `public void AddClick()`: 시작이면 `OnFeverStarted`, 게이지만 오르면 `OnGaugeChanged`를 냄. 피버 중이라 바뀐 게 없으면 아무 이벤트도 내지 않음
      - `private void Update()`: 피버 중일 때만 `Tick(Time.deltaTime)`을 부르고, `true`면 `OnFeverEnded`를 냄
      - 이벤트: `event Action<IReadOnlyFever> OnGaugeChanged`, `event Action<float> OnFeverStarted`(피버 시간), `event Action OnFeverEnded`
  - 유스케이스와 저장소 계층은 두지 않는다. 피버는 다른 매니저의 상태를 함께 바꾸지 않기 때문이다. 대미지에 곱하는 일은 인게임 `Capybara.Hit`이 맡는다(ADR-3).
- **Alternatives:**
  - A. 값 객체 교체형(`readonly struct FeverState`): `AddClick`, `Tick`이 새 값을 돌려준다. "방금 시작했다/끝났다"는 사건을 매니저가 옛 값과 새 값을 비교해 다시 알아내야 해서, 전이 판단이 매니저에 남는다. 시간에 따라 스스로 바뀌는 상태는 기존 값 객체와 성격도 다르다.
  - C. 매니저 직접형: 상태와 전이를 `FeverManager` 필드에 둔다. `outgame.md`의 "규칙의 본체는 `4.Domain`"을 어기고, MonoBehaviour·`Update`라 EditMode 테스트로 9.9초·10초 같은 경계를 확인하기 어렵다.
- **Consequences:**
  - 얻는 것: 경계("30번째에 시작", "10초에 끝")가 반환값으로 바로 드러나 테스트 문장과 1:1로 맞는다. 매니저는 `UpgradeManager.TryLevelUp`처럼 결과를 이벤트로 옮기기만 한다.
  - 포기한 것: 상태를 값 하나로 통째로 넘기거나 비교하기는 A보다 불편하다.
  - 나중에 저장하거나 서버가 판정하게 바꾸려면, `Upgrade`처럼 저장된 값을 받는 생성자나 서버 응답으로 상태를 맞추는 메서드를 `Fever`에 더하고, 매니저 `Awake`에 저장소를 넣는다.

### ADR-2. 게이지는 플레이어 클릭으로만 채운다

- **Context:** 정의서는 "카피바라를 누를 때마다 게이지가 찬다"고만 했다. 코드에서 카피바라를 때리는 쪽은 `Clicker`(`ClickType.Manual`)와 `AutoClicker`(`ClickType.Auto`) 둘이다.
- **Decision:** `ClickType.Manual`일 때만 `FeverManager.AddClick()`을 부른다. 오리 타격은 게이지를 바꾸지 않는다.
- **Alternatives:**
  - 클릭과 오리 둘 다 채우기: 정의서 문장과 다르고, 가만히 둬도 피버가 반복되어 "계속 누르면"이라는 개요와 어긋난다.
  - 둘 다 채우되 양을 다르게: 정의서에 없는 기획 값과 규칙이 생긴다.
- **Consequences:** 피버 빈도가 오리 간격이나 업그레이드에 흔들리지 않는다. 대신 방치하면 피버가 오지 않는다. 기존 `CameraShakeFeedback`, `EffectFeedback`처럼 "직접 누름에만 반응"하는 구분과 맞는다.

### ADR-3. 피버 중 모든 타격의 대미지를 두 배로, `Capybara.Hit`에서 곱한다

- **Context:** 정의서는 "피버 동안 대미지가 두 배"라고만 했다. `Capybara.Hit`에서는 대미지가 곧 얻는 골드이고 플로터 숫자다. `ingame.md`는 타격 입구를 `Capybara.Hit` 하나로 둔다.
- **Decision:**
  - 피버 중에는 Manual·Auto 모두 대미지 ×2이고, 골드와 플로터 숫자도 함께 ×2다.
  - `Capybara.Hit` 첫머리에서 `damage *= FeverManager.Instance.DamageMultiplier`로 곱한다.
  - 골드 지급과 피드백 재생이 끝난 뒤, `clickType == ClickType.Manual`이면 `FeverManager.Instance.AddClick()`을 부른다.
- **Alternatives:**
  - 플레이어 클릭만 두 배: 정의서에 없는 조건이 생긴다.
  - 보이는 대미지만 두 배: "대미지 = 골드" 관계가 깨져, 보이는 숫자와 실제로 얻는 골드가 달라진다.
  - `Clicker`와 `AutoClicker`에서 각각 곱하기: 같은 규칙이 두 군데로 갈라진다.
- **Consequences:** 곱하는 자리가 한 곳이라 Manual·Auto 모두에 걸리고, ADR-9의 순서가 한 메서드 안에서 보인다. 대신 `Capybara`가 `FeverManager`에 의존하게 된다. 이는 `outgame.md` 예외 3(인게임은 아웃게임 매니저를 부를 수 있다)에 맞는다. `Capybara.Hit`은 MonoBehaviour라 이 연결 자체는 「Play로 확인」으로 본다.

### ADR-4. 기획 값은 클릭 수(정수)와 초로, `FeverSpecSO` 에셋에 둔다

- **Context:** 정의서 비고에 "몇 번 눌러야 차는지, 피버가 몇 초인지는 아직 정하지 않았다"고 되어 있었다. `CLAUDE.md`와 `outgame.md`는 기획 값을 `Assets/07_Data`의 ScriptableObject에 두게 한다.
- **Decision:**
  - `FeverSpecSO` 에셋을 `Assets/07_Data`에 둔다. 값은 `RequiredClicks = 30`, `Duration = 10`이다.
  - 게이지는 누른 횟수 `int`로 세고, 화면에 넘길 때만 비율로 바꾼다.
  - `Fever` 생성자는 `RequiredClicks < 1`이나 `Duration <= 0`이면 예외를 던진다.
- **Alternatives:**
  - 비율(실수)로 세기: 0.1을 10번 더해도 1.0이 되지 않는 실수 오차로 "가득 참" 판정이 흔들린다.
  - 매니저 인스펙터에 두기: 기획 값 위치 규칙을 어긴다.
- **Consequences:** "29번이면 안 차고 30번이면 찬다"를 오차 없이 테스트할 수 있다. 값을 바꿀 때는 에셋만 고친다.

### ADR-5. 피버 중에는 게이지가 남은 시간만큼 줄어들고, 클릭은 세지 않는다

- **Context:** 정의서에는 "가득 차면 시작"과 "끝나면 게이지가 빈다"만 있고, 그 사이의 게이지와 클릭은 비어 있었다. 프리팹에는 쓰지 않는 `FeverGaugeFill_Fever` 스프라이트가 있었다.
- **Decision:**
  - 피버 중의 플레이어 클릭은 게이지를 바꾸지 않는다(`TryAddClick()`이 `false`, 상태는 그대로).
  - 화면에서는 게이지가 10초 동안 100%에서 0%로 줄어든다. 이때 `Fill` 그림은 `FeverGaugeFill_Fever`, `Percent`는 「MAX!」다.
  - 끝나면 `Main_FeverGaugeFill`, 채움 0, 「0%」로 돌아가고 `Banner`를 끈다.
- **Alternatives:**
  - 가득 찬 채 멈춤: 정의서 문장을 글자 그대로 따르고 화면이 단순하지만, 남은 시간이 보이지 않는다(인터뷰에서 추천했으나 고르지 않았다).
  - 피버 중 클릭도 다음 게이지에 쌓기: 끝난 뒤 0이 아닌 값에서 시작해 "끝나면 게이지가 빈다"와 어긋나고, 피버가 거의 이어진다.
- **Consequences:** 플레이어가 남은 시간을 볼 수 있다. 대신 계속 움직이는 표시가 생겨 `CLAUDE.md`의 "`Update`에서 매 프레임 다시 그리지 않는다"와 부딪힌다. 이 충돌은 ADR-6에서 푼다.

### ADR-6. 줄어드는 게이지는 피버 시작 이벤트에서 DOTween 트윈으로 그린다

- **Context:** ADR-5로 게이지가 10초 동안 움직여야 한다. `CLAUDE.md`는 UI가 이벤트로만 갱신하고 `Update`에서 매 프레임 다시 그리지 않게 한다. 프로젝트에는 DOTween이 이미 있다(`Capybara.cs`).
- **Decision:**
  - `UI_FeverGauge`가 `OnFeverStarted(duration)`를 받으면 `Fill.fillAmount`를 1에서 0으로 `duration` 동안 DOTween으로 줄인다. 트윈은 기본 설정(게임 시간)을 쓴다.
  - `OnFeverEnded`에서 트윈을 멈추고 기본 상태로 되돌린다. `OnDestroy`에서도 트윈을 멈춘다.
  - 피버가 끝나는 판정은 `FeverManager`/`Fever`가 한다. 트윈은 보여 주기만 한다.
- **Alternatives:**
  - 피버 중에만 UI `Update`로 매니저 값을 읽기: 값은 정확히 같지만 `CLAUDE.md` 규칙의 예외가 되고 리뷰에서 걸린다.
  - 매니저가 매 프레임 `OnFeverTimeChanged`를 내기: 형식만 Observer일 뿐 사실상 매 프레임 다시 그리는 것과 같다.
- **Consequences:** UI는 이벤트 세 개에만 반응해 규칙을 지킨다. 대신 화면의 게이지와 실제 남은 시간이 따로 흐른다. 같은 게임 시간을 쓰니 차이는 거의 없지만, 같다고 보장하지는 않는다. 그래서 규칙은 EditMode 테스트로, 줄어드는 모습은 「Play로 확인」으로 나눠 본다.

### ADR-7. 게이지와 피버 상태는 저장하지 않는다

- **Context:** 재화, 업그레이드, 출석은 계정마다 PlayerPrefs에 저장한다. 정의서에는 저장 요구가 없고, 피버는 "잠깐" 켜지는 상태다.
- **Decision:** 저장하지 않는다. `FeverManager`는 GameScene이 열릴 때마다 게이지 0, 피버 아님으로 시작한다. `5.Repository`와 PlayerPrefs 키는 만들지 않는다.
- **Alternatives:**
  - 게이지 수만 계정마다 저장: 저장소, 깨진 값 처리, 테스트가 늘고 클릭마다 저장하게 된다.
  - 피버 남은 시간까지 저장: 기기 시계에 기대야 해서 시계 조작 문제가 다시 생긴다.
- **Consequences:** 계층이 줄어 이슈가 작아진다. 대신 29번 누르고 앱을 끄면 진행이 사라진다. 나중에 저장하려면 ADR-1의 Consequences처럼 저장소를 더한다.

### ADR-8. 피버 시간은 게임 시간(`Time.deltaTime`)으로 잰다

- **Context:** 저장을 하지 않으니 시계 조작 문제는 없다. 다만 백그라운드나 `timeScale`일 때 피버 시간이 흐르는지는 정해야 했다. ADR-6의 트윈은 기본으로 게임 시간을 쓴다.
- **Decision:**
  - `FeverManager.Update`가 `Time.deltaTime`을 `Fever.Tick`에 넘긴다.
  - 흐른 시간의 합이 `Duration` 이상이면 피버가 끝난다. 넘친 시간은 버린다.
  - 피버가 아닐 때의 `Tick`은 아무것도 바꾸지 않는다.
- **Alternatives:**
  - `Time.unscaledDeltaTime`: 트윈도 `SetUpdate(true)`로 맞춰야 하고, 지금은 `timeScale`을 바꾸는 기능이 없어 얻는 게 없다.
  - 기기 시계(`DateTime`): 시계 의존과 시계 조작 문제가 생기고, 트윈과 시간 기준이 달라진다.
- **Consequences:** 게이지가 0이 되는 때와 실제로 끝나는 때가 맞는다. 도메인은 숫자만 받으니 EditMode 테스트로 9.9초, 10초, 15초를 바로 넣어 볼 수 있다. 대신 백그라운드에 오래 둬도 피버가 남아 있다.

### ADR-9. 배율은 타격 순간의 피버 여부로 정한다 (때리고 나서 채우기)

- **Context:** 한 번의 플레이어 클릭으로 "배율을 정해 때리기"와 "게이지 채우기"가 함께 일어나서, 순서에 따라 30번째 클릭의 골드가 달라진다.
- **Decision:** `Capybara.Hit`은 지금의 `DamageMultiplier`로 때린 뒤 `AddClick()`을 부른다. 30번째 클릭은 ×1이고, 31번째 클릭부터 ×2다. 오리 타격도 "타격 순간의 피버 여부"를 똑같이 따른다.
- **Alternatives:** 채우고 나서 때리기(30번째 ×2): "누른 순간의 상태"와 "적용되는 배율"이 달라져 규칙이 한 단계 복잡해진다.
- **Consequences:** 규칙이 한 줄("배율 = 타격 순간 피버 중 ? 2 : 1")로 끝나고, Manual과 Auto가 같은 순서 규칙을 따른다. 대신 30번째 클릭은 보상을 더 받지 못한다.

### ADR-10. 퍼센트는 내림으로 보여 준다

- **Context:** 30번 가운데 1번은 3.33…%라서 글자를 자르는 규칙이 필요했다. 프리팹 `Percent`의 기본 글자는 「0%」다.
- **Decision:** `Fever.GaugePercent = GaugeCount * 100 / RequiredClicks`(정수 나눗셈, 내림). `UI_FeverGauge`는 이 값에 `%`를 붙여 쓰고, `Fill.fillAmount`에는 `GaugeRatio`를 넣는다. 둘 다 `OnGaugeChanged`를 받을 때 바로 바꾼다.
- **Alternatives:**
  - 반올림: 필요 클릭 수를 키우면(예: 300) 피버가 아닌데 「100%」가 나올 수 있다.
  - 「12/30」처럼 횟수로 보여 주기: 프리팹이 의도한 퍼센트 표시와 다르다.
- **Consequences:** 어떤 필요 클릭 수에서도 "100%인데 피버 아님"이 나오지 않는다. 대신 처음에는 실제보다 조금 덜 차 보인다.

### ADR-11. `Outgame/Fever`에 두고, 계정을 읽지 않는다

- **Context:** 피버는 인게임에서 쓰는 상태지만 매니저, 이벤트, 기획 값 SO를 가진다. 기존 매니저(`CurrencyManager`, `UpgradeManager`, `AttendanceManager`)는 `Awake`에서 이메일을 읽고, 없으면 `LoginScene`을 연다.
- **Decision:**
  - 코드는 `Assets/01_Script/Outgame/Fever`(`3.Manager`, `4.Domain`)와 `Assets/01_Script/UI/Fever`에 둔다.
  - `FeverManager`는 GameScene의 `--- Manager ---` 아래에 두고, `DontDestroyOnLoad`를 쓰지 않으며, 이메일을 읽지 않는다.
- **Alternatives:** `Ingame/Fever`에 두기: `UI/Fever`가 인게임 코드를 참조하게 되는데, 이런 방향은 지금 저장소에 없다.
- **Consequences:**
  - `outgame.md` 예외 3에 따라 `Capybara` → `FeverManager` 방향만 생기고 반대는 없다.
  - `outgame.md`는 아웃게임을 "인게임 밖에서 쌓이는 상태"라고 정의하는데, 피버는 쌓이지도 저장되지도 않는다. 이 점은 알고 정했다.
  - 다른 계정으로 들어오면 GameScene이 새로 열리며 0부터 시작한다. 저장을 붙이면 다른 매니저처럼 이메일을 읽게 바꾼다.

## 4. Out of Scope

### 4.1 기능 안에서 미룬 것

| 항목 | 미룬 이유 | 나중에 할 때 |
| --- | --- | --- |
| 게이지·피버 상태 저장(계정별, 서버) | 정의서에 저장 요구가 없고, 피버는 잠깐 켜지는 상태다(ADR-7) | `IFeverRepository`와 구현을 더하고, `Fever`에 저장된 값을 받는 생성자를 둔다. 매니저가 이메일을 읽게 한다 |
| 백그라운드에서도 피버 시간이 흐르기 | 게임 시간으로 재기로 했다(ADR-8) | 시계 의존(`IClock` 같은 것)을 두고 끝 시각을 비교한다. 트윈 시간 기준도 함께 바꾼다 |
| 서버가 피버를 판정하기 | 지금은 서버가 없고 저장도 하지 않는다 | `Fever`를 서버 응답으로 맞추는 메서드를 더한다(ADR-1) |
| 오리 타격으로 게이지 채우기 | 정의서는 "누를 때마다"다(ADR-2) | `Capybara.Hit`의 `AddClick` 조건과 기획 값을 바꾼다 |
| 피버 중 클릭을 다음 게이지에 쌓기, 피버 시간 연장 | 정의서의 "끝나면 게이지가 빈다"와 어긋난다(ADR-5) | `Fever.TryAddClick`의 피버 중 규칙을 바꾼다 |
| 안 누르면 게이지가 줄어드는 규칙 | 정의서에 없다 | `Fever.Tick`이 피버가 아닐 때도 게이지를 줄이게 하고 기획 값을 더한다 |
| 피버 전용 사운드, 카메라·파티클 연출, `Banner` 등장 애니메이션 | 정의서에 없다. `Assets/04_Animation`은 요청 없이 고치지 않는다 | `OnFeverStarted`를 구독하는 연출을 더한다 |
| 피버 배율·시간·필요 클릭 수를 올리는 업그레이드 | 정의서에 없고 업그레이드는 5종으로 정해져 있다 | `UpgradeType`과 `FeverSpec`을 함께 바꾼다 |
| `CLAUDE.md`, `Docs/CodeReviewGuide.md`의 범위에 피버 넣기 | 기획 문서와 목적이 다른 변경이다 | 사람이 따로 요청할 때 고치고 따로 커밋한다 |

### 4.2 게임 전체에서 만들지 않는 것

`CLAUDE.md`의 "만들지 않는 것" 가운데 피버와 엮일 수 있는 것이다.

| 항목 | 피버와 엮이는 예 |
| --- | --- |
| 동료 3종과 동료 탭 | 동료 공격에 피버 배율 걸기, 피버 때 동료 스킬 발동 |
| 상점·결제·광고 | 광고를 보고 피버 바로 켜기나 시간 늘리기, 피버 부스터 판매 |
| 룰렛·퀘스트 | "피버 N번 하기" 퀘스트, 룰렛 보상으로 피버 |
| 랭킹·공지·펀챗 | 피버 횟수 랭킹, 피버 시작 알림 |
| 보너스 카피바라 | 피버 중 보너스 카피바라 등장 |
| 통계 화면 | 피버 횟수, 피버로 번 골드 통계 |

## 5. 용어 정의

| 기획의 말 | 코드 이름 | 뜻 |
| --- | --- | --- |
| 피버 모드 | `Fever`, `Fever.IsFever` | 게이지가 가득 찬 뒤 피버 시간 동안 대미지가 두 배가 되는 상태 |
| 피버 게이지 | `Fever.GaugeCount` | 피버가 아닐 때 누른 플레이어 클릭 수(0 ~ 필요 클릭 수) |
| 게이지 퍼센트 | `Fever.GaugePercent` | `GaugeCount × 100 / RequiredClicks`를 내림한 정수 |
| 게이지 비율 | `Fever.GaugeRatio` | `GaugeCount / RequiredClicks`. `Fill`의 채움 값 |
| 필요 클릭 수 | `FeverSpec.RequiredClicks` | 피버가 시작되는 클릭 수. 30 |
| 피버 시간 | `FeverSpec.Duration` | 피버가 이어지는 게임 시간(초). 10 |
| 남은 시간 | `Fever.RemainingTime` | 피버가 끝날 때까지 남은 게임 시간(초) |
| 대미지 배율 | `Fever.DamageMultiplier`, `FeverManager.DamageMultiplier` | 타격 순간 피버 중이면 2, 아니면 1 |
| 피버 기획 값 | `FeverSpec`, `FeverSpecSO` | 필요 클릭 수와 피버 시간을 담은 기획 값과 그 에셋 |
| 피버 매니저 | `FeverManager` | `Fever`를 들고 클릭·시간을 넘기고 이벤트를 내는 매니저 |
| 피버 화면 | `UI_FeverGauge` | HUD 아래의 피버 게이지와 배너 |
| 배너 | `Banner` (`UI_FeverGauge`의 자식) | 피버 동안 켜지는 「FEVER MODE」 표시 |
| 플레이어 클릭 | `ClickType.Manual` | 플레이어가 카피바라를 직접 누른 타격. 게이지를 채운다 |
| 오리의 자동 공격 | `AutoClicker`, `ClickType.Auto` | 오리가 일정 간격으로 때리는 타격. 게이지를 채우지 않는다 |
