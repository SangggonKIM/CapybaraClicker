# 출석체크 PRD

이 문서는 `spec-fixed.md`(확정 스펙)를 바탕으로, 무엇을 왜 만들고 어떤 구조로 정했는지를 정리한다. 세부 규칙과 수치는 `spec-fixed.md`가 기준이다.

## 1. 개요

### 1.1 무엇을 만드나

매일 한 번 출석 창에서 [보상 수령]을 누르면 골드나 젬을 받는 출석체크다. 1일차부터 7일차까지 칸이 7개 있고, 받을 때마다 한 칸씩 나아간다. 7일차를 받은 다음 날은 1일차부터 다시 시작한다.

출석은 누적 방식이다. 하루를 빠뜨려도 처음으로 돌아가지 않고 멈춘 칸에서 이어간다.

### 1.2 왜 만드나

- 매일 게임을 켤 이유를 준다. 하루에 한 번만 받을 수 있고, 날짜가 바뀌면 다시 받을 수 있다.
- 꾸준히 들어온 플레이어에게 젬을 준다. 젬은 3·6·7일차에 있어서, 칸을 더 채울수록 받는다.
- 누적 방식이라 하루를 놓쳐도 진행이 사라지지 않는다. 한 번 놓쳤다고 그만두는 일을 줄인다.

### 1.3 성공 기준

아래가 모두 되면 이 기능은 끝난 것이다.

| 번호 | 기준 | 확인 방법 |
| --- | --- | --- |
| S1 | 받을 수 있는 날 GameScene에 들어오면 출석 창이 자동으로 열린다 | Unity Editor에서 플레이 |
| S2 | HUD의 출석 버튼으로 언제든 창을 열고, 닫기 버튼으로 닫을 수 있다 | Unity Editor에서 플레이 |
| S3 | [보상 수령]을 누르면 그 칸의 보상이 재화에 더해지고, HUD의 재화 표시가 바로 바뀐다 | Unity Editor에서 플레이 |
| S4 | 같은 날에는 두 번 받을 수 없다. 버튼을 연타해도 한 번만 지급된다 | EditMode 테스트, 플레이 |
| S5 | 하루 이상 건너뛰어도 멈춘 칸 다음부터 받는다 | EditMode 테스트 |
| S6 | 7일차를 받은 날은 일곱 칸이 모두 "받음"으로 보이고, 다음 날은 1일차부터 받는다 | EditMode 테스트, 플레이 |
| S7 | 기기 시계를 뒤로 돌려도 보상을 받을 수 없다 | EditMode 테스트 |
| S8 | 게임을 껐다 켜도 진행이 유지되고, 계정마다 따로 저장된다 | Unity Editor에서 플레이 |
| S9 | 저장된 값이 깨져 있어도 오류 없이 "한 번도 받은 적 없음"으로 시작한다 | EditMode 테스트 |
| S10 | `spec-fixed.md` 8장의 경계를 모두 다룬 EditMode 테스트가 통과하고, Unity Console에 컴파일 오류가 없다 | Test Runner, Console |

## 2. 사용자 스토리

| 번호 | 누가 | 무엇을 하고 싶은가 | 왜 | 관련 성공 기준 |
| --- | --- | --- | --- | --- |
| U1 | 오늘 처음 들어온 플레이어 | 들어오자마자 출석 창을 보고 바로 보상을 받고 싶다 | 버튼을 찾지 않아도 오늘 받을 게 있다는 걸 알 수 있어서 | S1, S3 |
| U2 | 플레이어 | 출석 창에서 7일 동안 무엇을 받는지, 지금 몇 일차인지 보고 싶다 | 며칠 더 들어오면 젬을 받는지 알 수 있어서 | S2, S6 |
| U3 | 오늘 이미 받은 플레이어 | 창을 다시 열어도 오늘은 받았다는 걸 알고 싶다 | 받았는지 헷갈리지 않으려고 | S4 |
| U4 | 며칠 못 들어온 플레이어 | 돌아왔을 때 처음부터가 아니라 하던 칸부터 이어 받고 싶다 | 쌓아 온 진행이 사라지지 않아서 | S5 |
| U5 | 7일을 다 채운 플레이어 | 7일차를 받은 뒤 다 채웠다는 걸 보고, 다음 날 새 주기를 시작하고 싶다 | 다 채운 보람을 느끼고 계속 받으려고 | S6 |
| U6 | 계정이 여러 개인 플레이어 | 계정마다 출석이 따로 쌓이길 바란다 | 다른 계정의 진행과 섞이지 않게 하려고 | S8 |
| U7 | 게임을 켜 둔 채 자정을 넘긴 플레이어 | 창을 다시 열면 새 날 보상을 받고 싶다 | 게임을 껐다 켜지 않아도 받으려고 | S4 |

## 3. 기술 결정 (ADR)

결정마다 Context / Decision / Alternatives / Consequences로 적는다. 모든 결정은 확정이다.

### ADR-1. 전체 구조: 값 객체 교체형

- **Context:** 출석 규칙(누적, `오늘 > 마지막 날짜`, 칸 수 0~7, 저장·지급 순서)은 정해졌지만, 그 규칙을 어느 클래스가 어떤 모양으로 들고 있을지는 정해야 했다. 프로젝트에는 두 가지 선례가 있다. 재화는 `Currency` 값 객체를 매니저가 통째로 바꿔 끼우고, 업그레이드는 `Upgrade` 엔티티가 자기 상태를 바꾼다.
- **Decision:** 값 객체 교체형으로 한다.
  - `AttendanceRecord`(`readonly struct`)가 상태(받은 칸 수, 마지막 날짜)와 규칙을 함께 든다. 판단은 `CanClaim(today)`, `NextDay`, `GetSlotState(day, today)`가 맡고, 수령은 `Claim(today)`가 새 값을 돌려준다.
  - `AttendanceManager`는 이 값 하나를 들고, 수령하면 새 값으로 바꾸고 저장한 뒤 `OnAttendanceChanged(AttendanceRecord)`로 알린다.
  - 저장소는 `Load()` / `Save(AttendanceRecord)`로 값을 통째로 주고받는다.
- **Alternatives:**
  - **엔티티형:** `Attendance : IReadOnlyAttendance` 클래스가 `private set` 상태와 보상 표를 들고 `TryClaim(today)`로 자기 상태를 바꾼다. 저장소는 `IUpgradeRepository`처럼 값마다 메서드를 나눈다. 업그레이드와 모양이 같지만, 저장 순서(날짜 → 칸 수)를 매니저가 지켜야 하고 테스트 준비 코드가 늘어서 고르지 않았다.
  - **판정 분리형:** 상태는 데이터로만 두고 `IAttendanceJudge`가 판정해 `AttendanceSnapshot`을 만든다. 서버가 판정을 통째로 맡게 바꾸기 쉽지만, 프로젝트에 없던 개념이 둘 늘고 `outgame.md`의 "규칙의 본체는 4.Domain"과 어긋난다. 서버가 없는 지금은 이른 추상화라서 고르지 않았다.
- **Consequences:**
  - 규칙이 struct 하나의 순수 메서드에 모여서, `spec-fixed.md` 8장의 경계를 가짜 객체 없이 EditMode 테스트로 확인할 수 있다.
  - 저장 순서가 저장소 `Save` 안에 숨어서 매니저가 순서를 잊을 일이 없다.
  - `spec-fixed.md`의 파일 배치(7장)를 그대로 쓴다.
  - 서버가 판정까지 맡게 되면 그때 규칙을 서버로 옮기는 작업이 따로 필요하다.

### ADR-2. 출석 진행 방식: 누적

- **Context:** 기능 정의서에 "중간에 끊기지 않고 일주일을 채우면"이라는 문장이 있지만, 하루를 빠뜨렸을 때 어떻게 되는지는 정해져 있지 않았다.
- **Decision:** 누적 방식으로 한다. 하루를 빠뜨려도 멈춘 칸에서 이어가고, 하루에 한 칸만 받고, 7일차 다음 날은 1일차로 돌아간다.
- **Alternatives:**
  - **연속 출석(끊기면 1일차로):** 기능 정의서 문장에 가장 가깝지만, 하루 놓치면 진행이 사라져 이탈로 이어질 수 있다.
  - **연속 출석 + 7일 뒤 고정:** 7일을 채우면 7일차 보상을 계속 준다. 끊김 문제는 연속 출석과 같다.
- **Consequences:**
  - 저장할 상태가 받은 칸 수와 마지막 날짜 둘로 충분하고, "어제 받았나"를 따질 필요가 없다.
  - "끊기지 않아야 보상이 커진다"는 압박은 없어진다. 젬이 3·6·7일차에 있어서 칸을 더 채울수록 받는 구조는 남는다.

### ADR-3. 날짜 기준: 기기 현지 날짜와 `IClock`

- **Context:** 기능 정의서는 "현지시간 기준 24시"라고 적었다. 서버는 아직 없다.
- **Decision:** `DateTime.Now.Date`로 오늘을 정하고 시각 없이 날짜만 비교한다. 시계는 `IClock`(`4.Domain`)으로 감싸고, 기기 시계 구현은 `5.Repository`에 두고 매니저 `Awake`에서 만든다. `AttendanceRecord`는 오늘 날짜를 매개변수로만 받는다.
- **Alternatives:**
  - **서버 시각 + 계정 시간대:** 시계 조작을 막을 수 있지만 서버가 없어 지금 만들 수 없다.
  - **기기 UTC 날짜:** 시간대를 바꿔도 결과가 같지만, 한국에서는 오전 9시에 날짜가 바뀌어 "현지 24시"와 맞지 않는다.
  - **시계를 감싸지 않고 `DateTime.Now`를 직접 읽기:** 코드는 짧지만 테스트에서 날짜를 바꿀 수 없다.
- **Consequences:**
  - 테스트에서 가짜 날짜로 자정 전후와 7일차 다음 날을 확인할 수 있다.
  - 기기 시계를 앞으로 돌리는 조작은 막지 못한다. 서버가 붙으면 `IClock` 구현만 서버 시각으로 바꿔 막는다(ADR-1의 구조에서 고칠 곳은 여기와 저장소뿐이다).

### ADR-4. 수령 가능 판단: `오늘 > 마지막 날짜`, 저장하지 않음

- **Context:** 같은 날 다시 받기, 시계를 뒤로 돌린 경우, 게임을 켠 채 자정을 넘긴 경우를 모두 다뤄야 한다.
- **Decision:** `AttendanceRecord.CanClaim(today)`는 `한 번도 받은 적 없음 또는 오늘 > 마지막 날짜`일 때만 참이다. 이 값은 저장하지 않고, 창을 열 때와 수령 버튼을 누를 때마다 `_clock.Today`로 다시 계산한다.
- **Alternatives:**
  - **`오늘 != 마지막 날짜`:** 같은 날 재수령은 막지만, 시계를 뒤로 돌리면 다시 받을 수 있다.
  - **"받을 수 있음"을 매니저 필드로 들고 자정에 갱신:** 값이 낡지 않게 하려면 `Update`나 타이머로 시계를 계속 봐야 한다.
- **Consequences:**
  - 비교 한 번으로 재수령과 시계 역행을 함께 막는다.
  - 자정 처리 코드가 필요 없다. 대신 창이 열린 채 자정을 넘기면 창을 닫았다 열어야 새 날이 반영된다.

### ADR-5. 칸 수는 0~7, 7은 다음 날 1로

- **Context:** 7일차를 받은 그날과 다음 날 창이 어떻게 보일지 정해야 했다.
- **Decision:** 7일차를 받으면 칸 수 7을 그대로 저장한다. `NextDay`는 `칸 수 == 7 ? 1 : 칸 수 + 1`이다. `GetSlotState(day, today)`는 받을 수 있고 칸 수가 7이면 새 주기로 보고 모든 칸을 "아직"으로, 1일차를 "오늘 받을 칸"으로 돌려준다.
- **Alternatives:**
  - **7을 받으면 바로 0으로 저장(0~6):** 범위는 작아지지만, 7일차를 받은 순간 체크가 모두 사라져 다 채웠다는 걸 볼 수 없다.
- **Consequences:**
  - 7일을 채운 순간을 화면에서 볼 수 있다.
  - 칸 상태 규칙이 하나 늘지만 `AttendanceRecord`의 순수 메서드라서 6 → 7 → 1 경계를 바로 테스트할 수 있다.

### ADR-6. 보상 정의: `AttendanceRewardTableSO`

- **Context:** 보상 값은 프리팹 글자에만 적혀 있었고 코드가 읽을 수 있는 데이터가 없었다.
- **Decision:** `AttendanceRewardTableSO`를 `Assets/07_Data`에 두고, 칸마다 `[Serializable] AttendanceReward`(`CurrencyType` + 금액)를 넣는다. `AttendanceManager`가 `[SerializeField]`로 표를 받고(`UpgradeManager`와 같음), 쓸 때 `Currency` 값 객체로 바꾼다. 표가 딱 7칸인지 검사하고, 아니면 예외로 드러낸다. UI는 이 표를 읽어 칸의 글자를 채운다.
- **Alternatives:**
  - **코드 상수 배열:** 간단하지만 기획 값을 코드에 박게 되어 프로젝트 규칙과 맞지 않는다.
  - **프리팹 글자는 그대로 두고 지급 값만 코드에:** 화면 값과 실제 지급 값이 어긋날 수 있다.
- **Consequences:**
  - 화면 값과 지급 값이 한 곳에서 나온다. 보상을 바꾸려면 에셋만 고치면 된다.
  - 금액 검증은 `Currency` 생성자에 맡겨 따로 짜지 않는다.
  - 프리팹에 적힌 글자는 실행하면 표의 값으로 덮인다.

### ADR-7. 출석 상태와 저장소: `AttendanceRecord`, `PlayerPrefsAttendanceRepository`

- **Context:** 계정마다 받은 칸 수와 마지막 날짜를 저장해야 한다. 재화와 업그레이드는 인터페이스 + PlayerPrefs 구현으로 저장한다. 게임 서버 저장은 범위에 있지만 서버가 없다.
- **Decision:**
  - `AttendanceRecord` 생성자에서 칸 수 0~7과 "0칸이면 날짜 없음, 1칸 이상이면 날짜 있음"을 검사하고, 맞지 않으면 예외를 던진다.
  - `IAttendanceRepository { AttendanceRecord Load(); void Save(AttendanceRecord record); }`를 `4.Domain`에, `PlayerPrefsAttendanceRepository`를 `5.Repository`에 둔다.
  - 키는 `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`이고, 날짜는 `yyyy-MM-dd` + `CultureInfo.InvariantCulture`로 저장한다.
  - 값이 없거나, 읽을 수 없거나, 범위를 벗어나거나, 짝이 맞지 않으면 `Load`는 예외 없이 "한 번도 받은 적 없음"을 돌려준다.
- **Alternatives:**
  - **값마다 저장 메서드를 나누기(`LoadClaimedCount`, `SaveLastClaimDate` 등):** `IUpgradeRepository`와 모양이 같지만, 두 값의 짝 검사와 저장 순서가 저장소 밖으로 흩어진다.
  - **키 하나에 JSON:** 두 값이 항상 함께 저장되지만, 기존 저장소와 형식이 달라진다.
  - **지금 바로 서버 저장:** 서버가 없다.
- **Consequences:**
  - 저장소가 도메인 값 하나만 주고받아서, 서버로 바꿀 때 구현체만 바꿔 끼우면 된다.
  - 저장이 깨져도 게임은 멈추지 않는다. 대신 플레이어가 진행을 잃을 수 있다.
  - 키를 두 개 쓰기 때문에 저장 순서를 정해야 한다(ADR-8).

### ADR-8. 저장과 지급 순서: 유저에게 이득이 되는 쪽을 나중에

- **Context:** PlayerPrefs는 여러 키를 한꺼번에 저장하지 못하고, 수령은 출석 저장과 재화 지급 두 가지를 바꾼다. 중간에 앱이 꺼질 수 있다.
- **Decision:**
  - `PlayerPrefsAttendanceRepository.Save`는 날짜를 먼저, 칸 수를 나중에 기록하고 `PlayerPrefs.Save()`를 마지막에 한 번 부른다.
  - 유스케이스는 출석을 먼저 저장하고(`AttendanceManager.TryClaim`) 재화를 나중에 지급한다(`CurrencyManager.Add`).
- **Alternatives:**
  - **재화 먼저 지급 → 출석 저장:** 둘 사이에 앱을 강제 종료하는 방법으로 보상을 여러 번 받을 수 있다.
  - **칸 수 먼저 → 날짜 저장:** 둘 사이에 꺼지면 칸만 나아가고 날짜는 예전이라 같은 날 다시 받을 수 있다.
- **Consequences:**
  - 실패해도 보상을 한 번 못 받는 쪽으로 실패한다. 반복해서 악용할 수 있는 경로는 없다.
  - 아주 드물게 출석은 기록됐는데 재화를 못 받을 수 있다. 서버 저장이 붙으면 서버에서 기록과 지급을 한 번에 처리한다.
  - 업그레이드 구매("돈 먼저 빼기")와 순서는 반대지만 같은 원칙이다.

### ADR-9. 수령 처리와 연타 방지: `ClaimAttendanceRewardUseCase`

- **Context:** 수령은 `AttendanceManager`와 `CurrencyManager` 둘에 걸친 일이다. `outgame.md`는 매니저끼리 서로 참조하지 않게 한다.
- **Decision:**
  - `ClaimAttendanceRewardUseCase`가 `CanExecute()`와 `Execute()`를 가진다. `CanExecute`는 `AttendanceManager.CanClaimToday`를 읽는다.
  - `Execute`는 시작할 때 `CanExecute`를 다시 확인하고, 불가능하면 아무것도 바꾸지 않고 `false`를 돌려준다.
  - 가능하면 받을 칸의 보상을 먼저 구한 뒤 `AttendanceManager.TryClaim()` → `CurrencyManager.Add(보상)` 순서로 부르고 `true`를 돌려준다.
  - 화면 갱신은 `OnAttendanceChanged`, `OnCurrencyChanged` 이벤트로 퍼진다.
- **Alternatives:**
  - **`AttendanceManager`가 `CurrencyManager.Add`를 직접 부르기:** 코드는 짧지만 매니저끼리 참조하게 된다.
  - **UI에서 버튼을 꺼서 연타를 막기:** 같은 프레임의 두 번째 입력을 막지 못하고, UI가 규칙을 맡게 된다.
- **Consequences:**
  - `PurchaseUpgradeUseCase`와 같은 구조라 읽기 쉽다.
  - 같은 프레임에 두 번 눌려도 두 번째는 `오늘 > 마지막 날짜`에서 걸린다.
  - 보상을 `TryClaim` 전에 구해야 한다. 수령 뒤에는 칸 수가 바뀌어 다음 칸의 보상을 가리키기 때문이다.

### ADR-10. 화면 구조와 흐름: `UI_AttendancePopup`, `UI_AttendanceSlot`

- **Context:** 기능 정의서에는 "HUD 출석 버튼을 누르면 창이 열린다"만 있다. 프리팹에는 `Slot1`~`Slot7`, `ClaimButton`, `MessageText`, `CloseButton`이 있다.
- **Decision:**
  - `UI_AttendancePopup`은 창 열기·닫기, 자동 열기, 메시지, 수령 버튼, 이벤트 구독을 맡는다. `UI_AttendanceSlot`은 칸 하나의 보상 글자와 상태 표시를 맡는다.
  - 팝업은 `Start`에서 구독하고, `AttendanceManager.CanClaimToday`가 참이면 창을 자동으로 연다. 그 밖에는 HUD의 `AttendanceButton`으로 연다.
  - 팝업은 칸마다 `AttendanceManager.GetSlotState(day)`를 물어 칸에 넘긴다. 칸 상태는 받음(`DoneCover`·`Check`), 오늘 받을 칸(`Highlight`·`ReadyBg`), 아직의 세 가지다.
  - 받은 뒤에는 창을 열어 두고, `ClaimButton`을 누를 수 없게 하고, `MessageText`를 "내일 다시 오세요."로 바꾼다.
- **Alternatives:**
  - **버튼으로만 열기:** 기능 정의서 그대로지만, 오늘 받을 게 있다는 걸 버튼을 찾아야 안다.
  - **받으면 창을 바로 닫기:** 칸이 바뀌는 걸 볼 수 없다.
  - **매니저가 화면용 묶음(스냅숏)을 만들어 주기:** UI가 더 단순해지지만 ADR-1에서 고르지 않은 판정 분리형의 일부다.
- **Consequences:**
  - UI는 날짜를 비교하지 않고 매니저 값만 읽는다.
  - 자정을 넘기거나 백그라운드에서 돌아올 때 창을 자동으로 다시 열지 않는다. `Update`에서 시계를 보지 않는다.
  - 연출 오브젝트(`ReadyGlow`, `Sparkle`, `Confetti`, `FxRays`, `FxGlow`)는 건드리지 않는다.

### ADR-11. 매니저의 계정 참조와 배치: `AttendanceManager`

- **Context:** 저장소 키에 이메일이 필요하다. `CurrencyManager`와 `UpgradeManager`는 `Awake`에서 `AccountManager.Instance.Email`을 직접 읽는데, 이는 `outgame.md`의 "매니저끼리 서로 참조하지 않는다"와 어긋난다.
- **Decision:**
  - `AttendanceManager : SingletonBehaviour<AttendanceManager>`는 `Awake`에서 `base.Awake()`를 먼저 부르고, 이메일을 읽어 저장소와 기기 시계를 만들고, 저장된 `AttendanceRecord`를 불러온다. 이메일이 비어 있으면 `LoginScene`을 연다.
  - GameScene의 `--- Manager ---` 아래에 두고 `DontDestroyOnLoad`는 쓰지 않는다.
- **Alternatives:**
  - **바깥에서 이메일을 넣어 주기(`Initialize(email)`):** 규칙과 맞지만, 세 매니저를 함께 바꿔야 해서 이번 범위 밖의 파일을 고치게 된다.
- **Consequences:**
  - 기존 두 매니저와 모양이 같아서 읽고 고치기 쉽다.
  - 규칙과 어긋난다는 점을 알고 정했다. 세 매니저를 함께 고치는 일은 따로 리팩터링으로 나눈다.
  - 다른 계정으로 들어오면 GameScene이 새로 열리면서 매니저가 새 이메일로 다시 만들어진다.

## 4. Out of Scope

이번에 만들지 않는 것이다.

### 4.1 출석 기능 안에서 미룬 것

| 항목 | 미룬 이유 | 나중에 할 때 |
| --- | --- | --- |
| 기기 시계를 앞으로 돌리는 조작 막기 | 서버 시각이 없으면 막을 수 없다 | 게임 서버 저장이 붙을 때 `IClock`을 서버 시각으로 바꾼다 |
| 게임 서버 저장 | 서버가 아직 없다 | `IAttendanceRepository` 구현체를 바꿔 붙인다 |
| 서버에서 출석 기록과 지급을 한 번에 처리 | PlayerPrefs로는 할 수 없다 | 서버 저장과 함께 한다 |
| 자정에 맞춰 상태를 바꾸거나 창을 다시 열기 | `Update`에서 시계를 계속 봐야 하고, 플레이 중에 창이 튀어나오면 방해된다 | 필요하면 따로 요청한다 |
| 백그라운드에서 돌아올 때 다시 판단 | 범위를 넓히지 않기로 했다 | 필요하면 따로 요청한다 |
| 연출 오브젝트(`ReadyGlow`, `Sparkle`, `Confetti`, `FxRays`, `FxGlow`) 제어 | 이번에는 칸 상태 세 가지만 다룬다 | 프리팹에 설정된 그대로 둔다 |
| 연속 출석(끊기면 처음부터)과 그에 따른 보상 | 누적 방식으로 정했다 | — |
| `AccountManager`를 참조하지 않도록 매니저 세 개 리팩터링 | 이번 기능 범위 밖의 파일을 고치게 된다 | 따로 리팩터링 작업으로 한다 |

### 4.2 게임 전체에서 만들지 않는 것

CLAUDE.md의 범위에 따라 출석 보상과 엮일 수 있는 아래 기능은 만들지 않는다.

- 피버, 동료와 동료 탭
- 상점·결제·광고 (예: 광고를 보고 보상 두 배 받기)
- 룰렛·퀘스트 (예: 출석 퀘스트)
- 랭킹·공지·펀챗
- 소셜 로그인
- 통계 화면 (예: 누적 출석 일수 통계)

## 5. 용어 정의

| 기획의 말 | 코드 이름 | 뜻 |
| --- | --- | --- |
| 출석 | `AttendanceManager` | 계정의 출석 상태를 들고 바꾸고 저장하고 알리는 매니저 |
| 출석 창 | `UI_AttendancePopup` | 7칸과 [보상 수령] 버튼이 있는 창 |
| 칸 | `UI_AttendanceSlot` (프리팹 `Slot1`~`Slot7`) | 1일차부터 7일차까지 하나의 보상을 보여 주는 칸 |
| 출석 버튼 | `AttendanceButton` (HUD) | 출석 창을 여는 HUD 버튼 |
| [보상 수령] | `ClaimButton`, `ClaimAttendanceRewardUseCase` | 오늘 받을 칸의 보상을 받는 버튼과 그 처리 |
| 받은 칸 수 | `AttendanceRecord`의 칸 수 (`ClaimedCount`) | 이번 주기에 받은 칸의 수. 0~7 |
| 마지막으로 받은 날짜 | `AttendanceRecord`의 날짜 (`LastClaimDate`) | 마지막으로 보상을 받은 현지 날짜. 0칸이면 없음 |
| 출석 상태 | `AttendanceRecord` | 받은 칸 수와 마지막 날짜를 묶은 값 객체 |
| 출석 보상 | `AttendanceReward` | 칸 하나의 보상(`CurrencyType` + 금액) |
| 보상 표 | `AttendanceRewardTableSO` | 7칸의 보상을 담은 기획 값 에셋 |
| 오늘 | `IClock` | 오늘 날짜를 알려 주는 시계. 지금은 기기 현지 날짜 |
| 출석 저장소 | `IAttendanceRepository`, `PlayerPrefsAttendanceRepository` | 출석 상태를 저장하고 읽는 곳 |
| 출석 상태 변경 알림 | `OnAttendanceChanged` | 출석 상태가 바뀌면 UI에 알리는 이벤트 |
| 골드·젬 | `CurrencyType.Gold`, `CurrencyType.Gem` | 출석 보상으로 주는 재화 종류 |
| 재화 | `Currency`, `CurrencyManager` | 보상을 더하는 값 객체와 매니저 |
| 계정 | `Account`, `AccountManager` | 로그인한 계정. 이메일로 저장 키를 나눈다 |
| 받음 | 칸 상태 (`DoneCover`, `Check`) | 이번 주기에 이미 받은 칸 |
| 오늘 받을 칸 | 칸 상태 (`Highlight`, `ReadyBg`) | 다음 칸이면서 오늘 아직 받지 않았을 때 |
| 아직 | 칸 상태 | 그 밖의 칸 |
| 주기 | — | 1일차부터 7일차까지 한 바퀴 |
