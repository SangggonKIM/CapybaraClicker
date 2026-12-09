# 룰렛 기술 결정 (ADR)

`spec-fixed.md`(확정 스펙)의 규칙을 어떤 구조로 만들지 정한 기록이다. 규칙과 수치는 `spec-fixed.md`가 기준이고, 이 문서는 그 규칙을 어느 클래스가 어떤 모양으로 들고 있는지만 다룬다.

## 한눈에 보기

`.claude/rules/outgame.md`의 아웃게임 다섯 계층을 따른다. 도메인 폴더는 `Assets/01_Script/Outgame/Roulette`, 화면은 `Assets/01_Script/UI/Roulette`이다.

| 계층 | 클래스 | 하는 일 |
| --- | --- | --- |
| 1.Presentation | `UI_RouletteButton` | `RedDot` 켜고 끄기, 누르면 팝업 열기 |
| 1.Presentation | `UI_RoulettePopup` | 휠 회전 연출, 버튼·문구 상태, 돌리기 입력 전달 |
| 2.UseCase | `SpinRouletteUseCase` | 다시 확인 → 칸 뽑기 → 횟수 기록 → 재화 지급의 순서 |
| 3.Manager | `RouletteManager` | 룰렛 기록·칸 표·시계를 들고, 남은 횟수를 알려 주고, 기록을 바꾸고 저장하고 `OnRouletteChanged`로 알림 |
| 4.Domain | `RouletteRecord` | 돌린 횟수와 마지막으로 돌린 날짜. 남은 횟수와 새 날 판단 |
| 4.Domain | `RouletteSlot`, `RouletteTableSO` | 칸 6개의 보상 타입·갯수·가중치, 회전 시간, 값 검사, 가중치 뽑기 |
| 4.Domain | `IRouletteRepository` | 룰렛 기록 저장 약속 |
| 5.Repository | `PlayerPrefsRouletteRepository` | 이메일별 키로 PlayerPrefs에 저장 |

출석의 `IClock`·`DeviceClock`과 재화의 `Currency`·`CurrencyManager`는 새로 만들지 않고 그대로 쓴다.

---

## ADR-1. 전체 구조: 출석과 같은 값 객체 교체형

### 결정

룰렛 상태를 `RouletteRecord`라는 바뀌지 않는 값 객체(`readonly struct`)로 두고, `RouletteManager`가 돌릴 때마다 새 값으로 통째로 바꿔 끼운다. 출석(`AttendanceRecord` + `AttendanceManager`)과 같은 모양이다.

왜 이 구조인가:

- 룰렛 규칙은 출석 규칙과 뼈대가 같다. "날짜 하나 + 숫자 하나"를 들고, `오늘 > 마지막 날짜`로 새 날을 판단하고, 계정마다 저장한다(`spec-fixed.md` 2.2, 2.5). 이미 테스트로 검증된 출석 구조를 따르면 새로 고민할 것이 줄어든다.
- 규칙의 본체(남은 횟수 계산, 새 날 판단, 돌린 뒤의 새 값)가 Unity를 모르는 `4.Domain`에 모여서 EditMode 테스트로 바로 확인할 수 있다. `spec-fixed.md`의 테스트할 경계 장 대부분이 `RouletteRecord`와 `RouletteTableSO` 테스트로 끝난다.
- 룰렛은 재화(`CurrencyManager`)와 룰렛 기록 두 가지를 바꾸므로, `outgame.md` 규칙에 따라 순서는 유스케이스가 맡는다.

고르지 않은 안:

- 엔티티형(`Upgrade`처럼 `class`가 자기 상태를 `private set`으로 바꿈): 룰렛 상태는 레벨처럼 오래 쌓이는 값이 아니라 하루마다 다시 계산되는 값이라, 바꿔 끼우는 쪽이 "새 날이면 3번" 규칙을 표현하기 더 쉽다.
- 매니저가 int 두 개를 직접 들고 규칙도 매니저 안에 둠(피버처럼 단순하게): 파일은 줄지만 규칙이 `MonoBehaviour` 안에 들어가 EditMode 테스트가 어려워진다.

### 장단점

| 장점 | 단점 |
| --- | --- |
| 출석과 모양이 같아 읽는 사람이 바로 이해한다 | 출석과 비슷한 코드가 한 벌 더 생긴다(기록, 저장소) |
| 규칙이 `4.Domain`에 모여 EditMode 테스트가 쉽다 | 파일 수가 많다(계층마다 하나씩, 8개 안팎) |
| 값 객체라 "만들어진 기록은 늘 올바르다"를 생성자에서 지킨다 | 바뀔 때마다 새 값을 만드는 코드를 써야 한다 |

---

## ADR-2. 룰렛 기록: "돌린 횟수"를 저장하고 "남은 횟수"는 계산

### 결정

`RouletteRecord`는 **그날 돌린 횟수**(`SpinCount`, 0~3)와 **마지막으로 돌린 날짜**(`LastSpinDate`, 없을 수 있음)만 들고 있다. 남은 횟수는 저장하지 않고, 물어볼 때마다 오늘 날짜로 계산한다.

```
새 날           = LastSpinDate 없음  또는  today > LastSpinDate
GetRemaining(today) = 새 날 ? 3 : 3 - SpinCount
CanSpin(today)      = GetRemaining(today) > 0
Spin(today)         = new RouletteRecord(새 날 ? 1 : SpinCount + 1, today)
```

- 하루 횟수 3은 `RouletteRecord.DailySpinLimit` 상수로 둔다(`spec-fixed.md`에서 기획 값으로 빼지 않았다).
- `Spin`은 `CanSpin`이 거짓이면 예외를 던진다. 화면에서는 버튼이 막혀 있어 일어나지 않지만, 잘못 부르면 바로 드러나게 한다.

왜 이 구조인가:

- "이월 없음"(`spec-fixed.md` 2.1)이 식 한 줄로 끝난다. 새 날이면 어제 몇 번 돌렸든 상관없이 3이다. 남은 횟수를 저장하면 "날이 바뀌었을 때 누가 3으로 되돌리나"를 따로 처리해야 한다.
- 시계를 뒤로 돌린 경우(`today < LastSpinDate`)는 새 날이 아니므로 `3 - SpinCount`가 그대로 나온다. 따로 분기할 필요가 없다.
- 팝업을 연 채 자정이 지나도 저장된 값은 맞다. 다음에 물어볼 때 오늘 날짜로 다시 계산하기 때문이다(`spec-fixed.md` 2.2 마지막 줄).
- 출석이 "받은 칸 수 + 마지막 날짜"를 저장하고 "받을 수 있음"은 저장하지 않는 것과 같은 방식이다.

### 장단점

| 장점 | 단점 |
| --- | --- |
| 날짜가 바뀔 때 되돌리는 처리가 없다 | 남은 횟수를 읽을 때마다 시계를 읽는다(비용은 무시할 만하다) |
| 시계 뒤로 돌리기, 이월 없음, 자정 넘김이 같은 식으로 처리된다 | "남은 횟수"가 저장소에 없어 PlayerPrefs만 보고는 바로 알 수 없다 |
| 저장 값이 둘뿐이라 깨진 값 처리(0회, 날짜 없음)가 단순하다 | 하루 횟수를 기획 값으로 바꾸고 싶어지면 상수를 SO로 옮기고 생성자 검사도 고쳐야 한다 |

---

## ADR-3. 날짜 기준: 출석의 `IClock`·`DeviceClock`을 그대로 씀

### 결정

`RouletteManager`는 `Awake`에서 출석과 같은 `DeviceClock`을 만들어 `IClock`으로 들고 있고, 오늘 날짜를 `RouletteRecord`에 매개변수로 넘긴다. `RouletteRecord`는 시계를 직접 읽지 않는다. 출석 쪽 파일은 고치지 않는다.

왜 이 구조인가:

- `spec-fixed.md` 2.2는 "하루의 기준은 출석 보상과 같다"이다. 같은 시계 구현을 쓰면 두 기능의 하루 기준이 어긋날 수 없다.
- 도메인이 날짜를 매개변수로 받으므로 테스트에서 "어제", "내일", "23:59 → 00:00"을 마음대로 넣을 수 있다.
- 게임 서버 시각이 붙을 때(`spec-fixed.md` 2.2, 시계 앞으로 돌리기 막기) `IClock` 구현 하나만 바꾸면 출석과 룰렛이 함께 바뀐다.

고르지 않은 안:

- `IClock`·`DeviceClock`을 `Core`로 옮기고 두 기능이 함께 씀: 위치는 더 자연스럽지만 출석 파일을 옮겨야 해서 이번 범위 밖의 변경이 생긴다.
- 룰렛 전용 시계를 새로 만듦: 같은 코드가 두 벌이 되고, 나중에 한쪽만 서버 시각으로 바뀌면 하루 기준이 갈라진다.

### 장단점

| 장점 | 단점 |
| --- | --- |
| 출석과 하루 기준이 항상 같다 | 룰렛 매니저가 출석 도메인 폴더의 `DeviceClock`(5.Repository)을 `new`로 만든다. `outgame.md`의 "다른 도메인의 5.Repository는 건드리지 않는다"를 고치지는 않지만 참조는 한다 — 알고 정했다 |
| 서버 시각으로 바꿀 곳이 하나다 | 시계를 쓰는 기능이 더 늘면 `Core`로 옮기는 정리가 필요하다 |
| 테스트에서 날짜를 자유롭게 넣는다 | |

---

## ADR-4. 칸 표와 가중치 뽑기: `RouletteTableSO`가 뽑기를 맡고, 랜덤 값은 밖에서 받음

### 결정

- 칸 하나는 `[Serializable] RouletteSlot`(`CurrencyType` 보상 타입, 갯수, 가중치)이다. `ToCurrency()`로 `Currency` 값 객체를 돌려준다(출석의 `AttendanceReward`와 같다).
- `RouletteTableSO`(`Assets/07_Data/RouletteTable.asset`)가 칸 6개와 회전 시간(초)을 든다. 첫 값은 `spec-fixed.md` 3.1 표대로 넣는다.
- 뽑기는 `RouletteTableSO.PickIndex(int roll)`이 맡는다. `roll`은 `0 이상 TotalWeight 미만`의 정수이고, 칸 0부터 가중치를 누적해 `roll < 누적값`이 처음 참이 되는 칸을 돌려준다.

```
가중치 30/25/20/15/8/2
roll 0~29 → 칸 0, 30~54 → 칸 1, 55~74 → 칸 2, 75~89 → 칸 3, 90~97 → 칸 4, 98~99 → 칸 5
```

- 실제 랜덤 값(`UnityEngine.Random.Range(0, TotalWeight)`)은 유스케이스가 만들어 넘긴다.

왜 이 구조인가:

- 뽑기 규칙(`spec-fixed.md` 2.3)이 랜덤과 떨어져 있어서, 테스트에서 `roll`을 직접 넣어 경계(29 → 칸 0, 30 → 칸 1)를 정확히 확인할 수 있다. 랜덤 인터페이스(`IRandom`)를 따로 만들지 않아도 된다.
- 가중치 0인 칸은 누적값이 늘지 않아 `roll < 누적값`이 참이 될 수 없으므로 자동으로 뽑히지 않는다(`spec-fixed.md` 2.3). 별도 분기가 없다.
- 기획 값은 SO에 두고 코드에서는 읽기만 한다는 `outgame.md` 규칙을 따른다.

### 장단점

| 장점 | 단점 |
| --- | --- |
| 누적 경계를 테스트로 정확히 고정한다 | 랜덤 값을 만드는 곳(유스케이스)은 테스트하지 않는다. `Random.Range`의 범위 실수는 Play에서만 드러난다 |
| 가중치 0, 합이 100이 아닌 경우가 같은 식으로 처리된다 | SO가 데이터뿐 아니라 뽑기 동작도 갖게 된다 |
| 인터페이스가 하나 줄어 단순하다 | 서버가 뽑기를 하게 되면 유스케이스에서 `roll` 대신 서버 결과를 받도록 바꿔야 한다 |

---

## ADR-5. 칸 표 값 검사: 에디터는 경고, 실행 중에는 돌리기만 막음

### 결정

- `RouletteTableSO.Validate()`는 `spec-fixed.md` 3.3의 네 조건(정확히 6칸, 갯수 1 이상, 가중치 0 이상, 가중치 합 1 이상)을 검사하고 어긴 내용의 오류 문구 목록을 돌려준다. 비어 있으면 올바른 표다.
- 에디터: `RouletteTableSO.OnValidate()`가 `Validate()`를 불러 어긴 것이 있으면 `Debug.LogWarning`을 남긴다.
- 실행 중: `RouletteManager.Awake`가 `Validate()`를 불러 어긴 것이 있으면 `Debug.LogError`를 남기고 `IsTableValid`를 거짓으로 둔다. `CanSpin`은 `IsTableValid`도 함께 본다.

왜 이 구조인가:

- `spec-fixed.md` 3.3은 "실행 중이면 돌리기를 막고 오류 로그를 남긴다"이다. 출석은 표가 잘못되면 `Awake`에서 예외를 던지지만, 룰렛은 게임 전체를 멈추지 않고 룰렛만 막아야 한다.
- 검사가 한 메서드에 있어서 에디터 경고와 실행 중 막기가 같은 기준을 쓴다. "조건 위반이다" 경계들을 `Validate()` 테스트 하나로 확인한다.
- 값을 조용히 고쳐 쓰지 않는다(`spec-fixed.md` 3.3).

### 장단점

| 장점 | 단점 |
| --- | --- |
| 잘못된 표가 있어도 게임의 다른 기능은 돌아간다 | 출석(예외로 멈춤)과 처리 방식이 다르다 — 스펙이 다르게 정해서 알고 정했다 |
| 에디터와 실행 중이 같은 검사를 쓴다 | 실행 중 오류는 로그로만 보여서 Console을 보지 않으면 놓칠 수 있다 |
| 검사 결과를 테스트로 바로 확인한다 | `CanSpin`이 횟수와 표 두 가지를 보게 되어 조건이 하나 늘어난다 |

---

## ADR-6. 돌리기 순서: 유스케이스가 한 번에 처리, 룰렛 기록을 먼저 저장

### 결정

`SpinRouletteUseCase.Execute(out int slotIndex)`가 「돌리기」를 누른 순간 아래를 차례로 한다. 불가능하면 아무것도 바꾸지 않고 `false`를 돌려준다.

1. `RouletteManager.CanSpin`으로 다시 확인한다(오늘 날짜로 다시 계산).
2. `roll`을 만들고 `RouletteTableSO.PickIndex(roll)`로 당첨 칸을 뽑는다.
3. `RouletteManager.TrySpin()`으로 기록을 바꾸고 저장한 뒤 `OnRouletteChanged`를 알린다.
4. `CurrencyManager.Add(당첨 칸.ToCurrency())`로 재화를 지급한다.
5. `slotIndex`를 화면에 돌려준다. 화면은 이 칸에 멈추도록 휠을 돌린다.

왜 이 구조인가:

- `spec-fixed.md` 2.4는 결과 확정, 횟수 차감, 지급을 누르는 순간 한 번에 하라고 정했다. 회전 연출이 시작되기 전에 저장까지 끝나므로 회전 중 앱을 꺼도 결과가 바뀌지 않는다.
- 룰렛과 재화 두 매니저에 걸친 일이라 `outgame.md` 규칙대로 유스케이스가 맡고, 매니저끼리는 서로 모른다.
- 기록을 먼저 저장하고 재화를 나중에 준다. PlayerPrefs는 두 값을 한꺼번에 저장하지 못하므로 그 사이에 앱이 꺼질 수 있는데, 이때 "횟수만 빠지고 젬은 못 받음"이 "젬은 받고 횟수는 그대로(다시 돌리기 가능)"보다 낫다. 출석 PRD의 ADR-8(유저에게 이득이 되는 쪽을 나중에)과 같은 기준이다.
- `TrySpin`이 `OnRouletteChanged`를 바로 알리므로 HUD의 `RedDot`이 누르는 순간 꺼진다(`spec-fixed.md` 4.1).

### 장단점

| 장점 | 단점 |
| --- | --- |
| 회전 중 앱 종료, 연타, 결과 고르기 꼼수가 모두 막힌다 | 두 저장 사이에 앱이 꺼지면 플레이어가 젬 하나를 잃을 수 있다(아주 드묾) |
| 출석 수령과 같은 순서라 일관된다 | 화면은 결과를 이미 알고 있어서, 미리 보이지 않게 하는 처리가 따로 필요하다(ADR-7) |
| 서버가 붙으면 3~4단계를 서버 요청 하나로 바꾸면 된다 | 유스케이스 하나가 다섯 단계를 맡는다 |

---

## ADR-7. HUD 재화 숫자를 멈춘 뒤에 바꾸기: `UI_Currency`가 화면 갱신만 잠시 멈춤

### 결정

- 재화는 ADR-6대로 누르는 순간 `CurrencyManager.Add`로 더해지고, `CurrencyManager`는 평소처럼 `OnCurrencyChanged`를 알린다. 매니저는 고치지 않는다.
- `UI_Currency`에 `Hold(CurrencyType type)`와 `Release(CurrencyType type)`를 더한다. 잠긴 타입은 알림을 받아도 글자를 다시 그리지 않고, `Release`할 때 `CurrencyManager.Get(type)`으로 지금 값을 한 번 그린다.
- `UI_RoulettePopup`은 `[SerializeField]`로 HUD의 `UI_Currency`를 받아, 돌리기 직전에 당첨 칸의 타입을 `Hold`하고, 휠이 멈춰 결과 문구를 띄운 뒤 `Release`한다.

왜 이 구조인가:

- `spec-fixed.md` 2.4(누르는 순간 지급)와 4.4(멈추기 전에는 HUD 숫자가 바뀌지 않음)를 함께 지키려면, "데이터는 바로 바뀌고 화면만 늦게 그린다"로 나눌 수밖에 없다.
- "언제 보여 주나"는 화면의 일이므로 화면 계층 안에서 끝낸다. `CLAUDE.md`의 "매니저는 UI를 모른다"를 지킨다.
- 당첨 칸의 타입만 잠그므로, 젬 칸이 나오면 오리 자동 공격으로 오르는 골드는 평소처럼 보인다.

고르지 않은 안:

- 휠이 멈춘 뒤에 `CurrencyManager.Add`를 부름: 회전 중 앱을 끄면 젬을 잃어 `spec-fixed.md` 2.4를 어긴다.
- `CurrencyManager.Add(amount, notify: false)` 같은 알리지 않는 더하기를 만듦: 화면 사정 때문에 매니저 API가 바뀌고, 나중에 알림을 다시 보내는 일도 매니저가 맡게 된다.

### 장단점

| 장점 | 단점 |
| --- | --- |
| 매니저와 도메인은 그대로이고 화면만 바뀐다 | 룰렛 범위 밖 파일인 `UI_Currency`를 고친다 |
| 저장과 표시가 분리되어 회전 중 앱 종료에도 안전하다 | 화면끼리(`UI_RoulettePopup` → `UI_Currency`) 참조가 생겨 Inspector 연결이 하나 늘어난다 |
| 잠근 타입만 멈추므로 다른 재화 표시에 영향이 적다 | 골드 칸이 나오면 회전 3초 동안 오리 자동 공격의 골드 증가도 함께 멈춰 보인다(스펙 4.4대로라 알고 정했다) |
| | `Release`를 빠뜨리면 숫자가 계속 멈춰 있다. 팝업이 꺼질 때(`OnDisable`)도 `Release`해서 막는다 |

---

## ADR-8. 저장소: `PlayerPrefsRouletteRepository`, 이메일별 키

### 결정

- `IRouletteRepository`(`4.Domain`)는 `RouletteRecord Load()`와 `void Save(RouletteRecord record)` 두 메서드만 갖는다.
- `PlayerPrefsRouletteRepository`(`5.Repository`)는 생성자로 로그인한 이메일을 받고, 키 `{이메일}_Roulette_SpinCount`, `{이메일}_Roulette_LastSpinDate`에 저장한다. 날짜 형식은 `"yyyy-MM-dd"` + `CultureInfo.InvariantCulture`다.
- 읽을 수 없거나 범위 밖이거나 짝이 맞지 않는 값(예: 돌린 횟수 2인데 날짜 없음)은 "한 번도 돌리지 않음"(`new RouletteRecord(0, null)`)으로 읽는다.
- `RouletteManager.Awake`에서 `AccountManager.Instance.Email`로 저장소를 만든다. 이메일이 없으면 출석처럼 로그인 씬으로 돌아간다.

왜 이 구조인가:

- `spec-fixed.md` 2.5(앱을 다시 켜도 유지, 계정마다 따로)를 출석·재화와 같은 방식으로 지킨다. 세 기능이 같은 키 규칙(`{이메일}_도메인_값`)을 쓴다.
- 인터페이스 뒤에 두어 게임 서버 저장이 붙을 때 구현만 바꾼다(`outgame.md`).
- 깨진 값을 "0회 돌림"으로 읽으면 플레이어가 그날 3번을 다시 받을 수 있지만, 룰렛이 영영 막히는 것보다 낫다. 출석 저장소와 같은 기준이다.

### 장단점

| 장점 | 단점 |
| --- | --- |
| 출석·재화와 같은 저장 방식이라 따로 배울 것이 없다 | 기기 PlayerPrefs라 기기를 바꾸면 기록이 따라가지 않는다(서버 저장 전까지) |
| 계정 전환 시 이메일 키만 바뀌어 자연스럽게 분리된다 | 깨진 값이면 그날 횟수가 다시 3이 될 수 있다 |
| 서버 저장으로 바꿀 곳이 구현 하나다 | 출석 저장소와 거의 같은 코드가 한 벌 더 생긴다 |

---

## ADR-9. 화면: 회전 중 상태는 `UI_RoulettePopup`만 들고 있음

### 결정

- **`UI_RouletteButton`**: `UI_RouletteButton` 프리팹에 붙인다. `Start`에서 `RouletteManager.OnRouletteChanged`를 구독해 `RemainingCount > 0`이면 `RedDot`을 켜고, 누르면 `UI_RoulettePopup.Open()`을 부른다.
- **`UI_RoulettePopup`**: `UI_RoulettePopup` 프리팹에 붙인다.
  - `Open()`: 칸 표로 `Amount0~5`·`GemIcon0~5`를 채우고, 남은 횟수로 `RemainingText`·`SpinButton`·`MessageText`를 그린다(`spec-fixed.md` 4.3).
  - 「돌리기」: `SpinRouletteUseCase.Execute(out slotIndex)`가 참이면 `_isSpinning = true`, 두 버튼을 끄고, 코루틴으로 `Wheel`을 감속 회전시켜 `slotIndex` 칸이 `Pin` 아래에 오게 멈춘다. 멈추면 결과 문구 → `UI_Currency.Release` → `_isSpinning = false` → 버튼 상태를 다시 그린다.
  - 회전 시간은 `RouletteTableSO`의 값을 읽는다.
- "회전 중"은 매니저 상태가 아니라 화면 상태(`_isSpinning`)로 둔다.

왜 이 구조인가:

- 회전 중인지는 연출이 끝났는지의 문제이고 저장하거나 다른 기능이 알 필요가 없다. 규칙상 결과는 누를 때 이미 끝났다(ADR-6).
- 화면은 매니저를 직접 읽고 이벤트를 구독하며, 값을 바꾸는 일만 유스케이스를 거친다(`outgame.md` 예외 1). 출석 팝업(`UI_AttendancePopup`)과 같은 모양이다.
- 제공된 프리팹과 자식 이름을 그대로 쓴다(`CLAUDE.md` UI 규칙).

### 장단점

| 장점 | 단점 |
| --- | --- |
| 매니저가 연출을 몰라서 도메인 테스트가 단순하다 | 회전 각도 계산과 버튼 상태 전환은 EditMode 테스트로 확인하지 못하고 Play에서 본다 |
| 출석 팝업과 같은 모양이라 익숙하다 | `UI_RoulettePopup`이 연출, 버튼 상태, 문구, 재화 표시 잠금까지 맡아 커진다 |
| 회전 중 상태가 저장되지 않아 앱 재시작 후 꼬일 일이 없다 | 팝업을 연 채 자정이 지나면 화면이 바로 바뀌지 않는다(스펙 2.2대로라 알고 정했다) |
