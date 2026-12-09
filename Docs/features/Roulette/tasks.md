# 룰렛 태스크 분해

`spec-fixed.md`(확정 스펙)와 `adr.md`(기술 결정)를 수직 슬라이싱 원칙으로 나눈 태스크 목록이다. 태스크 하나는 도메인부터 화면까지 한 줄로 관통하는 작은 기능이며, 태스크 하나만 끝내도 Play에서 눈으로 확인할 수 있는 동작이 있다. 태스크는 만드는 순서대로 번호를 매겼고, 앞 태스크의 결과만 쓴다.

## 읽는 법

- 완료 조건은 Given-When-Then 형식이다. `Given {처음 상태}일 때, When {동작}하면, Then {보이는 결과}다.`
- **EditMode 테스트로 확인**: `Assets/01_Script/Tests/Editor/Roulette`의 EditMode(단위) 테스트로 확인한다.
- **Play로 확인**: EditMode 테스트로 확인할 수 없는 것(씬, 프리팹, 입력, 화면 표시, 연출, 앱 재시작)을 Unity Editor에서 Play로 확인한다.
- 모든 태스크는 공통으로 Unity Console에 컴파일 오류가 없고, 기존 EditMode 테스트가 모두 통과해야 끝난다.
- PlayerPrefs를 건드리는 테스트는 테스트 전용 이메일 키를 쓰고, 테스트가 끝나면 그 키를 지운다.

## 순서 한눈에 보기

| 순서 | 태스크 | Play에서 눈으로 확인하는 동작 | 앞 태스크에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | HUD 룰렛 버튼을 누르면 칸 표가 그려진 팝업이 열린다 | HUD 상단 오른쪽 버튼을 누르면 팝업이 열리고, 휠 6칸에 칸 표의 갯수·아이콘이 보이고, 닫기로 닫힌다 | — |
| 2 | 「돌리기」를 누르면 휠이 돌아 당첨 칸에 멈추고 젬을 받는다 | 휠이 3초 동안 감속하며 돌아 `Pin` 아래 칸에 멈추고, 결과 문구 뒤에 HUD 젬이 오른다. 3번 돌리면 버튼이 막히고 `RedDot`이 꺼진다 | 칸 표, `RouletteManager`, 팝업 열기·그리기 |
| 3 | 남은 횟수가 저장되고 계정마다 따로 센다 | 앱을 다시 켜도 남은 횟수가 그대로이고, 0회면 「내일 다시 방문해주세요!」가 보이며, 다른 계정은 3/3이다 | `RouletteRecord`, 돌리기 흐름 전체 |

---

## 태스크 1. HUD 룰렛 버튼을 누르면 칸 표가 그려진 팝업이 열린다

### 설명

HUD 상단 오른쪽의 룰렛 버튼을 누르면 `UI_RoulettePopup`이 열린다. 휠 6칸의 갯수와 아이콘은 프리팹 글자가 아니라 칸 표 에셋(`RouletteTable`)의 값으로 그려진다. 칸 표 값이 잘못되면 에디터에서 경고가 나온다. 이 태스크에서는 아직 돌릴 수 없고, `RemainingText`는 「남은 횟수: 3/3」으로 보인다.

- **만드는 것**
  - `4.Domain`: `RouletteSlot`(`[Serializable]`, 보상 타입·갯수·가중치, `ToCurrency()`), `RouletteTableSO`(칸 6개, 회전 시간, `SlotCount = 6`, `TotalWeight`, `Validate()`, `OnValidate()` 경고)
  - `3.Manager`: `RouletteManager`(`[SerializeField]` 칸 표, `Awake`에서 `Validate()` → 어기면 `Debug.LogError`와 `IsTableValid = false`, `GetSlot(index)`)
  - `UI/Roulette`: `UI_RouletteButton`(누르면 팝업 열기), `UI_RoulettePopup`(`Open()`에서 `Amount0~5` 글자와 `GemIcon0~5` 아이콘을 칸 표로 채움, `CloseButton`으로 닫기)
  - `Assets/07_Data`: `RouletteTable` 에셋(`spec-fixed.md` 3.1 첫 값, 회전 시간 3초)
  - 씬·프리팹 (사람이 Unity Editor에서)
    - `--- Manager ---` 아래에 `RouletteManager` 오브젝트를 만들고 `RouletteTable` 에셋을 연결한다
    - HUD 상단 오른쪽에 `UI_RouletteButton` 인스턴스를 놓고 스크립트를 붙인다
    - HUD 아래에 `UI_RoulettePopup` 인스턴스를 꺼 둔 채 놓고 스크립트를 붙인 뒤 자식(`Amount0~5`, `GemIcon0~5`, `RemainingText`, `SpinButton`, `CloseButton`, `MessageText`)과 젬·골드 아이콘 스프라이트(`UI_ic_gem`, `UI_ic_gold`)를 Inspector에서 연결한다
- **이번에 하지 않는 것:** 돌리기, 휠 회전, 횟수 차감, 재화 지급, `RedDot`, 날짜, 저장
- **관련:** `spec-fixed.md` 3.1·3.2·3.3·4.1·4.2, ADR-4, ADR-5, ADR-9

### 완료 조건

**EditMode 테스트로 확인**

- Given 첫 값 칸 표(갯수 1·2·3·5·10·30, 가중치 30/25/20/15/8/2)일 때, When `Validate()`하면, Then 오류 문구 목록이 비어 있다.
- Given 칸이 5개인 칸 표일 때, When `Validate()`하면, Then 칸 수 위반 문구가 하나 나온다.
- Given 칸이 7개인 칸 표일 때, When `Validate()`하면, Then 칸 수 위반 문구가 하나 나온다.
- Given 칸 2의 갯수가 0인 칸 표일 때, When `Validate()`하면, Then 갯수 위반 문구가 나온다.
- Given 칸 3의 가중치가 -1인 칸 표일 때, When `Validate()`하면, Then 가중치 위반 문구가 나온다.
- Given 6칸 모두 가중치가 0인 칸 표일 때, When `Validate()`하면, Then 가중치 합 위반 문구가 나온다.
- Given 칸 4의 가중치만 0이고 나머지는 1 이상인 칸 표일 때, When `Validate()`하면, Then 오류 문구 목록이 비어 있다(가중치 0 칸 허용).
- Given 첫 값 칸 표일 때, When `TotalWeight`를 읽으면, Then 100이다.
- Given 보상 타입 젬, 갯수 10인 칸일 때, When `ToCurrency()`하면, Then `Currency(CurrencyType.Gem, 10)`이다.

**Play로 확인**

- Given GameScene을 Play했을 때, When HUD를 보면, Then 상단 오른쪽에 룰렛 버튼이 있다.
- Given 팝업이 닫혀 있을 때, When 룰렛 버튼을 누르면, Then `UI_RoulettePopup`이 열리고 「룰렛」 제목이 보인다.
- Given 팝업이 열렸을 때, When 휠을 보면, Then 6칸에 1·2·3·5·10·30과 젬 아이콘이 보인다.
- Given `RouletteTable` 에셋에서 칸 0을 골드 50으로 바꿨을 때, When 팝업을 열면, Then 칸 0에 50과 골드 아이콘이 보인다.
- Given 팝업이 열렸을 때, When `RemainingText`를 보면, Then 「남은 횟수: 3/3」이다.
- Given 팝업이 열렸을 때, When `CloseButton`을 누르면, Then 팝업이 닫힌다.
- Given `RouletteTable` 에셋의 칸 하나 가중치를 -1로 바꿨을 때, When Inspector에서 값을 고치면, Then Console에 경고가 나온다.
- Given 가중치 합이 0인 칸 표로 Play했을 때, When Console을 보면, Then 오류 로그가 나오고 게임의 다른 기능(카피바라 클릭, 출석)은 그대로 동작한다.

---

## 태스크 2. 「돌리기」를 누르면 휠이 돌아 당첨 칸에 멈추고 젬을 받는다

### 설명

「돌리기」를 누르는 순간 가중치로 당첨 칸을 뽑고, 횟수를 1 줄이고, 젬을 지급한다. 휠은 약 3초 동안 감속하며 돌아 당첨 칸이 `Pin` 아래에 오게 멈추고, 멈춘 뒤에 결과 문구와 HUD 젬 숫자가 바뀐다. 도는 동안 두 버튼은 막힌다. 하루 3번을 다 쓰면 「돌리기」가 막히고 HUD 버튼의 `RedDot`이 꺼진다. 오늘 날짜로 새 날을 판단하므로 Play 중 자정을 넘기면 다시 3번이 된다. 남은 횟수는 메모리에만 있어서 Play를 다시 시작하면 3/3으로 돌아온다.

- **만드는 것**
  - `4.Domain`: `RouletteRecord`(`readonly struct`, `SpinCount`, `LastSpinDate`, `DailySpinLimit = 3`, `GetRemaining(today)`, `CanSpin(today)`, `Spin(today)`, 생성자 검증), `RouletteTableSO.PickIndex(int roll)`
  - `3.Manager`: `RouletteManager`에 `DeviceClock`(`IClock`), `RouletteRecord`(처음엔 `new RouletteRecord(0, null)`), `RemainingCount`, `CanSpin`(횟수와 `IsTableValid`), `TrySpin()`, `OnRouletteChanged`를 더함
  - `2.UseCase`: `SpinRouletteUseCase`(`CanExecute`, `Execute(out int slotIndex)`: 다시 확인 → `Random.Range(0, TotalWeight)` → `PickIndex` → `TrySpin` → `CurrencyManager.Add`)
  - `UI/Currency`: `UI_Currency`에 `Hold(CurrencyType)`, `Release(CurrencyType)`
  - `UI/Roulette`: `UI_RoulettePopup`에 돌리기(`_isSpinning`, 버튼 비활성, 코루틴 감속 회전, 결과 문구, `Release`, `OnDisable`에서도 `Release`), 남은 횟수로 `RemainingText`·`SpinButton` 그리기. `UI_RouletteButton`에 `OnRouletteChanged` 구독과 `RedDot` 켜고 끄기
  - 씬·프리팹 (사람이 Unity Editor에서): `UI_RoulettePopup`에 HUD의 `UI_Currency`를 연결하고, `UI_RouletteButton`에 `RedDot`을 연결한다
- **이번에 하지 않는 것:** 저장, 계정별 분리, 0회일 때 「내일 다시 방문해주세요!」 문구
- **관련:** `spec-fixed.md` 2.1~2.4·4.1·4.3·4.4·4.5, ADR-1, ADR-2, ADR-3, ADR-4, ADR-6, ADR-7, ADR-9

### 완료 조건

**EditMode 테스트로 확인**

- Given 한 번도 돌린 적 없는 기록(`0회, 날짜 없음`)일 때, When `GetRemaining(오늘)`하면, Then 3이다.
- Given 한 번도 돌린 적 없는 기록일 때, When `Spin(오늘)`하면, Then 돌린 횟수 1, 마지막 날짜 오늘인 새 기록이고 `GetRemaining(오늘)`은 2다.
- Given 오늘 2번 돌린 기록일 때, When `Spin(오늘)`하면, Then `GetRemaining(오늘)`은 0이다.
- Given 오늘 3번 돌린 기록일 때, When `CanSpin(오늘)`하면, Then 거짓이다.
- Given 오늘 3번 돌린 기록일 때, When `Spin(오늘)`하면, Then 예외가 나고 원래 기록은 바뀌지 않는다.
- Given 마지막 날짜가 오늘이고 1번 돌린 기록일 때, When `GetRemaining(오늘)`하면, Then 2다(초기화하지 않음).
- Given 마지막 날짜가 어제이고 3번 돌린 기록일 때, When `GetRemaining(오늘)`하면, Then 3이다.
- Given 마지막 날짜가 어제이고 1번 돌린 기록일 때, When `GetRemaining(오늘)`하면, Then 3이다(이월 없음).
- Given 마지막 날짜가 어제이고 3번 돌린 기록일 때, When `Spin(오늘)`하면, Then 돌린 횟수 1, 마지막 날짜 오늘이다.
- Given 마지막 날짜가 내일(시계를 뒤로 돌림)이고 3번 돌린 기록일 때, When `GetRemaining(오늘)`하면, Then 0이다.
- Given 어제 23:59에 3번 돌린 기록일 때, When `GetRemaining(오늘 00:00)`하면, Then 3이다.
- Given 돌린 횟수가 -1 또는 4일 때, When `RouletteRecord`를 만들면, Then 예외가 난다.
- Given 돌린 횟수 0인데 날짜가 있거나, 돌린 횟수 1 이상인데 날짜가 없을 때, When `RouletteRecord`를 만들면, Then 예외가 난다.
- Given 가중치 30/25/20/15/8/2일 때, When `PickIndex(0)`, `PickIndex(29)`, `PickIndex(30)`, `PickIndex(54)`, `PickIndex(55)`, `PickIndex(97)`, `PickIndex(98)`, `PickIndex(99)`하면, Then 차례로 칸 0, 0, 1, 1, 2, 4, 5, 5다.
- Given 칸 1의 가중치가 0인 칸 표(30/0/20/15/8/2)일 때, When `PickIndex`에 `0`부터 `TotalWeight - 1`까지 모두 넣으면, Then 칸 1은 한 번도 나오지 않는다.
- Given 칸 3만 가중치 5이고 나머지가 0인 칸 표일 때, When `PickIndex`에 0~4를 넣으면, Then 모두 칸 3이다.
- Given `roll`이 -1 또는 `TotalWeight`일 때, When `PickIndex`하면, Then 예외가 난다.

**Play로 확인**

- Given 팝업이 3/3으로 열렸을 때, When 「돌리기」를 누르면, Then 즉시 `RemainingText`가 「남은 횟수: 2/3」이 되고 `SpinButton`과 `CloseButton`이 회색이 된다.
- Given 휠이 돌기 시작했을 때, When 지켜보면, Then 약 3초 동안 빠르게 돌다 느려지며 한 칸이 `Pin` 아래에 오도록 멈춘다.
- Given 휠이 도는 중일 때, When HUD 젬 숫자를 보면, Then 바뀌지 않는다.
- Given 휠이 멈췄을 때, When 화면을 보면, Then `MessageText`에 「젬 N개 획득!」이 나오고, 그 뒤 HUD 젬이 N만큼 올라 있으며, N은 `Pin` 아래 칸의 숫자와 같다.
- Given 휠이 도는 중일 때, When 「돌리기」와 닫기를 연타하면, Then 반응이 없고 횟수는 1만 줄어든다.
- Given 휠이 도는 중일 때, When 오리 자동 공격을 보면, Then 골드가 계속 오른다.
- Given 휠이 멈춘 뒤일 때, When 다시 「돌리기」를 누르면, Then 결과 문구가 지워지고 다시 돈다.
- Given 2번 돌려 1/3일 때, When 마지막으로 「돌리기」를 누르면, Then 누르는 순간 HUD 룰렛 버튼의 `RedDot`이 꺼지고, 멈춘 뒤에도 `SpinButton`은 회색이다.
- Given Play를 막 시작했을 때, When HUD 룰렛 버튼을 보면, Then `RedDot`이 켜져 있다.
- Given `RouletteTable` 에셋에서 칸 0을 골드로 바꿨고 칸 0이 당첨됐을 때, When 휠이 멈추면, Then 「골드 N개 획득!」이 나오고 HUD 골드가 오르며 젬은 그대로다.
- Given 가중치 합이 0인 칸 표로 Play했을 때, When 팝업을 열면, Then `SpinButton`이 회색이라 돌릴 수 없다.

---

## 태스크 3. 남은 횟수가 저장되고 계정마다 따로 센다

### 설명

룰렛 기록(돌린 횟수, 마지막으로 돌린 날짜)을 로그인한 이메일별로 PlayerPrefs에 저장한다. 앱을 다시 켜도 그날 남은 횟수가 유지되고, 다른 계정은 따로 센다. 남은 횟수 0으로 팝업을 열면 「내일 다시 방문해주세요!」가 보인다. 기기 날짜를 다음 날로 바꾸고 다시 켜면 3/3이 된다.

- **만드는 것**
  - `4.Domain`: `IRouletteRepository`(`Load()`, `Save(RouletteRecord)`)
  - `5.Repository`: `PlayerPrefsRouletteRepository`(이메일 생성자, 키 `{이메일}_Roulette_SpinCount`·`{이메일}_Roulette_LastSpinDate`, 날짜 `"yyyy-MM-dd"` + `InvariantCulture`, 깨진 값은 `new RouletteRecord(0, null)`)
  - `3.Manager`: `RouletteManager.Awake`에서 `AccountManager.Instance.Email`로 저장소를 만들고 불러옴(이메일이 없으면 경고 후 로그인 씬), `TrySpin`에서 `Save`
  - `UI/Roulette`: `UI_RoulettePopup.Open()`에서 남은 횟수가 0이면 `MessageText`에 「내일 다시 방문해주세요!」, 1 이상이면 비움
- **이번에 하지 않는 것:** 기기 시계를 앞으로 돌리는 조작 막기(서버 시각이 붙을 때), 게임 서버 저장
- **관련:** `spec-fixed.md` 2.5·4.3·4.4 마지막 줄·5, ADR-6, ADR-8

### 완료 조건

**EditMode 테스트로 확인**

- Given 테스트 이메일로 저장한 적이 없을 때, When `Load()`하면, Then 돌린 횟수 0, 날짜 없음이다.
- Given 돌린 횟수 2, 날짜 2026-12-09를 `Save`했을 때, When 같은 이메일로 새 저장소를 만들어 `Load()`하면, Then 돌린 횟수 2, 날짜 2026-12-09다.
- Given 이메일 A로 돌린 횟수 3을 저장했을 때, When 이메일 B로 `Load()`하면, Then 돌린 횟수 0, 날짜 없음이다.
- Given 돌린 횟수 키에 "abc"가 들어 있을 때, When `Load()`하면, Then 돌린 횟수 0, 날짜 없음이다.
- Given 날짜 키에 "2026/12/09"처럼 형식이 다른 값이 들어 있을 때, When `Load()`하면, Then 돌린 횟수 0, 날짜 없음이다.
- Given 돌린 횟수 키에 5(범위 밖)가 들어 있을 때, When `Load()`하면, Then 돌린 횟수 0, 날짜 없음이다.
- Given 돌린 횟수 2인데 날짜 키가 없을 때, When `Load()`하면, Then 돌린 횟수 0, 날짜 없음이다.
- Given 빈 문자열 또는 공백 이메일일 때, When `PlayerPrefsRouletteRepository`를 만들면, Then 예외가 난다.
- 모든 저장소 테스트는 테스트 전용 이메일 키를 쓰고, 끝나면 그 키를 지운다.

**Play로 확인**

- Given 오늘 2번 돌려 1/3일 때, When Play를 멈췄다가 다시 시작해 팝업을 열면, Then 「남은 횟수: 1/3」이고 `RedDot`이 켜져 있다.
- Given 오늘 3번 다 돌렸을 때, When Play를 다시 시작해 팝업을 열면, Then 「남은 횟수: 0/3」, `SpinButton`은 회색, `MessageText`는 「내일 다시 방문해주세요!」이고 `RedDot`은 꺼져 있다.
- Given 3번째를 돌려 0/3이 된 직후일 때, When 휠이 멈추면, Then 「젬 N개 획득!」이 보이고, 팝업을 닫았다 다시 열면 「내일 다시 방문해주세요!」가 보인다.
- Given 휠이 도는 중일 때, When Play를 멈추고 다시 시작하면, Then 줄어든 횟수가 보이고 HUD 젬은 그 회차 보상만큼 올라 있다.
- Given 계정 A로 3번 다 돌렸을 때, When 로그아웃하고 계정 B로 로그인해 팝업을 열면, Then 「남은 횟수: 3/3」이다.
- Given 오늘 3번 다 돌렸을 때, When 기기 날짜를 다음 날로 바꾸고 Play를 다시 시작하면, Then 「남은 횟수: 3/3」이고 `RedDot`이 켜져 있다.
- Given 오늘 3번 다 돌렸을 때, When 기기 날짜를 전날로 바꾸고 Play를 다시 시작하면, Then 「남은 횟수: 0/3」 그대로다.

---

## 스펙과 태스크의 연결

`spec-fixed.md`의 테스트할 경계 장의 줄이 어느 태스크에서 다뤄지는지 정리했다. 빠진 줄이 없어야 한다.

| 테스트할 경계 | 태스크 |
| --- | --- |
| 한 번도 돌린 적 없으면 남은 횟수는 3이다 | 2 |
| 남은 횟수 3 → 2, 1 → 0 | 2 |
| 남은 횟수가 0이면 돌릴 수 없고, 남은 횟수와 재화가 바뀌지 않는다 | 2 (기록 예외 테스트, Play의 회색 버튼) |
| 마지막 날짜가 오늘이면 초기화하지 않는다 | 2 |
| 마지막 날짜가 어제이면 3이 된다 / 이월 없음 | 2 |
| 마지막 날짜가 내일(시계 뒤로)이면 초기화하지 않는다 | 2, 3 (Play) |
| 23:59 → 00:00이면 새 날이다 | 2 |
| 당첨 칸의 보상 타입 재화가 갯수만큼 는다 / 골드 칸이면 골드만 는다 | 1 (`ToCurrency`), 2 (Play) |
| 가중치 0 칸은 뽑히지 않는다 / 한 칸만 1 이상이면 항상 그 칸 | 2 |
| 누적 경계(0~29 → 칸 0, 30 → 칸 1) | 2 |
| 6칸이 아니면, 갯수 0 이하, 가중치 음수, 가중치 합 0이면 조건 위반 | 1 |
| 가중치 합이 0이면 돌릴 수 없다 | 1 (조건 위반), 2 (Play의 회색 버튼) |
| 첫 값 칸 표는 조건을 모두 지킨다 | 1 |
| 남은 횟수가 1 이상이면 `RedDot`을 켜고, 0이면 끈다 | 2 (Play) |
| 계정 A에서 다 써도 계정 B는 3이다 | 3 |
