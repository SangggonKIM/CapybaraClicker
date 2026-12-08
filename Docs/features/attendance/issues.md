# 출석체크 이슈 분해

`prd.md`를 수직 슬라이싱 원칙으로 나눈 이슈 목록이다. 이슈 하나는 도메인부터 화면까지 한 줄로 관통하는 작은 기능이며, 이슈 하나만 끝내도 Play에서 보여 줄 수 있는 동작이 있다. 이슈는 앞 이슈의 결과를 쓰는 순서로 놓았다.

## 읽는 법

- 완료 조건은 Given-When-Then 형식이다.
- **EditMode 테스트로 확인**: `Assets/01_Script/Tests/Editor/Attendance`의 EditMode 테스트로 확인한다.
- **Play로 확인**: EditMode 테스트로 확인할 수 없어 Unity Editor에서 Play로 확인한다.
- 모든 이슈는 공통으로 Unity Console에 컴파일 오류가 없고, 기존 EditMode 테스트가 모두 통과해야 끝난다.

## 순서 한눈에 보기

| 순서 | 이슈 | 화면에서 보여 줄 수 있는 동작 | 앞 이슈에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 출석 창을 열고 7일 보상 보기 | HUD 버튼으로 창을 열고 닫으며, 7칸에 보상 표의 값이 보인다 | — |
| 2 | 오늘 보상 받기 | [보상 수령]을 누르면 재화가 늘고, 같은 날 다시 받을 수 없다 | 보상 표, 출석 창 |
| 3 | 칸 상태와 7일 주기 보기 | 받은 칸·오늘 받을 칸·아직인 칸이 구별되고, 7일차 다음 날 1일차로 돌아간다 | 출석 상태, 매니저, 수령 |
| 4 | 출석 진행 저장 | 게임을 껐다 켜도 진행이 남고, 계정마다 따로 쌓인다 | 출석 상태, 매니저 |
| 5 | 들어오면 출석 창 자동으로 열기 | 받을 수 있는 날 GameScene에 들어오면 창이 바로 열린다 | 수령 판단, 저장된 진행 |

---

## 이슈 1. 출석 창을 열고 7일 보상 보기

### 설명

HUD의 출석 버튼으로 출석 창을 열고 닫는다. 창의 7칸에는 보상 표(`AttendanceRewardTableSO`)에 적은 보상이 보인다. 아직 수령은 할 수 없다.

- **만드는 것**
  - `4.Domain`: `AttendanceReward`(`[Serializable]`, `CurrencyType` + 금액, `Currency`로 바꾸는 기능), `AttendanceRewardTableSO`(7칸 검사 포함)
  - `Assets/07_Data`: 보상 표 에셋(1·2·4·5일차 100 골드, 3·6·7일차 5 젬)
  - `UI/Attendance`: `UI_AttendancePopup`(열기·닫기, 칸 채우기), `UI_AttendanceSlot`(`Day`·`Amount` 글자, 재화 아이콘)
  - 프리팹·씬: `UI_AttendancePopup`에 스크립트를 붙이고, HUD의 `AttendanceButton`에 연결한다
- **이번에 하지 않는 것:** 수령, 칸 상태 표시, 저장, 자동 열기
- **관련:** S2, U2, ADR-6, ADR-10

### 완료 조건

**EditMode 테스트로 확인**

- Given 7칸의 보상 표가 있을 때, When 보상 표를 검사하면, Then 예외 없이 통과한다.
- Given 칸 수가 7이 아닌 보상 표(6칸, 8칸, 빈 표)가 있을 때, When 보상 표를 검사하면, Then 몇 칸인지 적힌 예외가 난다.
- Given 금액이 음수이거나 NaN인 칸이 있을 때, When 그 칸을 `Currency`로 바꾸면, Then 예외가 난다.
- Given 3일차가 5 젬인 보상 표가 있을 때, When 3일차 보상을 `Currency`로 바꾸면, Then `CurrencyType.Gem` 5가 나온다.

**Play로 확인**

- Given GameScene을 Play 중일 때, When HUD의 출석 버튼을 누르면, Then 출석 창이 열린다.
- Given 출석 창이 열려 있을 때, When `CloseButton`을 누르면, Then 창이 닫힌다.
- Given 출석 창이 열려 있을 때, When 7칸을 보면, Then 칸마다 보상 표의 일차, 금액, 재화 아이콘이 보인다(1·2·4·5일차 100 골드, 3·6·7일차 5 젬).
- Given 보상 표 에셋에서 1일차 금액을 바꿨을 때, When 다시 Play해서 창을 열면, Then 1일차 칸에 바꾼 금액이 보인다.
- Given 세로 해상도 1080×2400일 때, When 창을 열면, Then 글자가 `LilitaOne SDF` 또는 `ONE-Mobile-POP SDF`로 보이고 칸이 화면 안에 들어온다.

---

## 이슈 2. 오늘 보상 받기

### 설명

출석 창에서 [보상 수령]을 누르면 다음 칸의 보상을 받는다. 하루에 한 번만 받을 수 있다. 진행은 아직 메모리에만 있어서 Play를 다시 시작하면 처음부터다(저장은 이슈 4).

- **만드는 것**
  - `4.Domain`: `AttendanceRecord`(`readonly struct`, 칸 수 0~7·칸 수와 날짜 짝 검사, `CanClaim(today)`, `Claim(today)`, `NextDay`), `IClock`
  - `5.Repository`: 기기 현지 날짜를 돌려주는 시계 구현
  - `3.Manager`: `AttendanceManager`(`SingletonBehaviour`, `AttendanceRecord`·`IClock`·보상 표를 든다, `CanClaimToday`, 다음 칸 보상, `TryClaim()`, `OnAttendanceChanged`)
  - `2.UseCase`: `ClaimAttendanceRewardUseCase`(`CanExecute`, `Execute`: 재확인 → 보상 먼저 구하기 → `TryClaim` → `CurrencyManager.Add`)
  - `UI/Attendance`: `UI_AttendancePopup`에 `ClaimButton`과 `MessageText`를 연결하고 `OnAttendanceChanged`를 구독한다
  - 씬: `--- Manager ---` 아래에 `AttendanceManager`를 두고 보상 표를 연결한다
- **이번에 하지 않는 것:** 칸 상태 표시, 저장, 자동 열기
- **관련:** S3, S4, S7, U1, U3, U7, ADR-1, ADR-3, ADR-4, ADR-8, ADR-9

### 완료 조건

**EditMode 테스트로 확인**

- Given 한 번도 받은 적 없는 출석 상태(0칸)일 때, When 오늘 받을 수 있는지 물으면, Then 받을 수 있고 다음 칸은 1일차다.
- Given 0칸인 출석 상태일 때, When 오늘 받으면, Then 칸 수 1, 마지막 날짜 오늘인 새 값이 나오고 원래 값은 바뀌지 않는다.
- Given 오늘 이미 받은 출석 상태일 때, When 오늘 받을 수 있는지 물으면, Then 받을 수 없다.
- Given 3칸을 받고 마지막 날짜가 오늘보다 5일 전일 때, When 오늘 받으면, Then 칸 수는 4가 된다(누적, 처음으로 돌아가지 않음).
- Given 마지막으로 받은 날이 오늘보다 뒤일 때(시계 역행), When 오늘 받을 수 있는지 물으면, Then 받을 수 없다.
- Given 마지막 날짜가 어제 23시 59분일 때, When 오늘 0시 1분에 받을 수 있는지 물으면, Then 받을 수 있다(시각 없이 날짜만 비교).
- Given 칸 수가 0~7 밖이거나, 0칸인데 날짜가 있거나, 1칸 이상인데 날짜가 없을 때, When `AttendanceRecord`를 만들면, Then 예외가 난다.
- Given 받을 수 없는 출석 상태일 때, When `Claim(today)`을 부르면, Then 예외가 난다(호출하는 쪽이 먼저 확인해야 한다).

**Play로 확인**

- Given 출석 창을 열었고 오늘 아직 받지 않았을 때, When [보상 수령]을 누르면, Then 1일차 보상(100 골드)이 더해지고 HUD의 골드 표시가 바로 바뀐다.
- Given 오늘 보상을 받았을 때, When 창을 보면, Then `ClaimButton`은 누를 수 없고 `MessageText`는 "내일 다시 오세요."다.
- Given 오늘 보상을 받았을 때, When 창을 닫았다 다시 열면, Then 여전히 받을 수 없다.
- Given 오늘 아직 받지 않았을 때, When [보상 수령]을 빠르게 여러 번 누르면, Then 보상은 한 번만 더해진다.
- Given 출석 창이 열려 있고 오늘 아직 받지 않았을 때, When 창을 보면, Then `MessageText`는 "오늘 출석 보상을 받으세요."다.

---

## 이슈 3. 칸 상태와 7일 주기 보기

### 설명

출석 창의 칸이 받음·오늘 받을 칸·아직의 세 상태로 구별되어 보인다. 7일차를 받은 날은 일곱 칸이 모두 받음으로 보이고, 다음 날은 새 주기로 1일차부터 받는다.

- **만드는 것**
  - `4.Domain`: 칸 상태 종류(받음, 오늘 받을 칸, 아직), `AttendanceRecord.GetSlotState(day, today)`, 7칸을 받은 뒤 다음 날 1일차로 돌아가는 `Claim`
  - `3.Manager`: `AttendanceManager.GetSlotState(day)`
  - `UI/Attendance`: `UI_AttendanceSlot`이 상태에 따라 `DoneCover`·`Check`, `Highlight`·`ReadyBg`를 켜고 끈다. `UI_AttendancePopup`은 창을 열 때와 `OnAttendanceChanged`를 받을 때 칸 상태를 다시 그린다
- **이번에 하지 않는 것:** 연출 오브젝트(`ReadyGlow`, `Sparkle`, `Confetti`, `FxRays`, `FxGlow`) 제어, 저장, 자동 열기
- **관련:** S6, U2, U3, U5, ADR-5, ADR-10

### 완료 조건

**EditMode 테스트로 확인**

- Given 2칸을 받았고 오늘 아직 받지 않았을 때, When 칸 상태를 물으면, Then 1·2일차는 받음, 3일차는 오늘 받을 칸, 4~7일차는 아직이다.
- Given 2칸을 받았고 오늘 이미 받았을 때, When 칸 상태를 물으면, Then 1·2일차는 받음, 3~7일차는 아직이다.
- Given 0칸일 때, When 칸 상태를 물으면, Then 1일차는 오늘 받을 칸, 2~7일차는 아직이다.
- Given 6칸을 받았을 때, When 다음 날 받으면, Then 칸 수는 7이 되고 그날 칸 상태는 일곱 칸 모두 받음이다.
- Given 7칸을 받은 다음 날일 때, When 칸 상태를 물으면, Then 1일차는 오늘 받을 칸, 2~7일차는 아직이다(새 주기).
- Given 7칸을 받은 다음 날일 때, When 다음 칸과 그 보상을 물으면, Then 1일차이고 1일차 보상이다.
- Given 7칸을 받은 다음 날일 때, When 받으면, Then 칸 수는 1이 된다.
- Given 1일차~7일차가 아닌 일차(0, 8)일 때, When 칸 상태를 물으면, Then 예외가 난다.

**Play로 확인**

- Given 오늘 아직 받지 않은 처음 상태일 때, When 출석 창을 열면, Then 1일차 칸에만 `Highlight`·`ReadyBg`가 켜져 있다.
- Given 출석 창이 열려 있을 때, When [보상 수령]을 누르면, Then 창을 닫지 않아도 1일차 칸이 `DoneCover`·`Check`로 바뀌고 강조가 꺼진다.
- Given 1일차를 받은 뒤 기기 날짜를 하루 뒤로 옮기고 Play를 다시 하지 않은 상태일 때, When 창을 닫았다 다시 열면, Then 2일차 칸이 오늘 받을 칸으로 보이고 [보상 수령]을 누를 수 있다.

---

## 이슈 4. 출석 진행 저장

### 설명

출석 진행이 계정마다 PlayerPrefs에 저장되어, 게임을 껐다 켜도 이어진다. 저장된 값이 깨져 있으면 오류 없이 처음부터 시작한다.

- **만드는 것**
  - `4.Domain`: `IAttendanceRepository`(`Load()`, `Save(AttendanceRecord)`)
  - `5.Repository`: `PlayerPrefsAttendanceRepository`(키 `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`, 날짜 `yyyy-MM-dd` + InvariantCulture, 날짜 → 칸 수 순서로 기록한 뒤 `PlayerPrefs.Save()` 한 번, 깨진 값은 0칸)
  - `3.Manager`: `AttendanceManager.Awake`에서 `base.Awake()` 뒤에 로그인 이메일로 저장소를 만들고 저장된 상태를 불러온다. 이메일이 없으면 `LoginScene`을 연다. `TryClaim`에서 새 값을 저장한다
- **이번에 하지 않는 것:** 게임 서버 저장, 자동 열기
- **관련:** S8, S9, U4, U6, ADR-7, ADR-8, ADR-11

### 완료 조건

**EditMode 테스트로 확인**

- Given 3칸·2026-12-08을 저장했을 때, When 같은 이메일의 저장소로 불러오면, Then 3칸·2026-12-08이 나온다.
- Given 저장된 값이 없을 때, When 불러오면, Then 예외 없이 0칸·날짜 없음이 나온다.
- Given 칸 수 자리에 숫자가 아닌 글자, 날짜 자리에 `yyyy-MM-dd`가 아닌 글자가 저장되어 있을 때, When 불러오면, Then 예외 없이 0칸·날짜 없음이 나온다.
- Given 칸 수가 8 또는 -1로 저장되어 있을 때, When 불러오면, Then 0칸·날짜 없음이 나온다.
- Given 칸 수는 3인데 날짜가 비어 있을 때, When 불러오면, Then 0칸·날짜 없음이 나온다(짝이 맞지 않음).
- Given 이메일 A로 3칸을 저장했을 때, When 이메일 B의 저장소로 불러오면, Then 0칸·날짜 없음이 나온다(계정마다 따로 저장).
- Given 이메일이 비어 있을 때, When 저장소를 만들면, Then 예외가 난다.
- Given 기기 문화권이 한국어가 아닐 때(예: `ar-SA`), When 저장한 뒤 불러오면, Then 같은 날짜가 나온다.
- 각 테스트는 테스트 전용 이메일 키를 쓰고, 끝나면 그 키를 지운다.

**Play로 확인**

- Given 로그인해서 1일차를 받았을 때, When Play를 멈췄다 같은 계정으로 다시 들어와 창을 열면, Then 1일차는 받음이고 오늘은 받을 수 없다.
- Given 계정 A로 1일차를 받았을 때, When 처음 쓰는 계정 B로 들어와 창을 열면, Then 1일차가 오늘 받을 칸이고 받을 수 있다.
- Given 로그인하지 않은 채 GameScene을 Play로 열었을 때, When 매니저가 시작되면, Then 경고 로그를 남기고 `LoginScene`을 연다.

---

## 이슈 5. 들어오면 출석 창 자동으로 열기

### 설명

GameScene에 들어왔을 때 오늘 받을 수 있으면 출석 창이 자동으로 열린다. 이미 받은 날에는 열리지 않고, HUD 버튼으로만 연다.

- **만드는 것**
  - `UI/Attendance`: `UI_AttendancePopup.Start`에서 `AttendanceManager.CanClaimToday`를 읽어 참이면 창을 연다
- **이번에 하지 않는 것:** 자정이나 백그라운드에서 돌아올 때 다시 자동으로 열기
- **관련:** S1, U1, ADR-10

### 완료 조건

**EditMode 테스트로 확인**

- 이 이슈는 화면 동작만 더하며, 판단(`CanClaimToday`)은 이슈 2의 `AttendanceRecord.CanClaim` 테스트로 이미 확인한다. 새 EditMode 테스트는 없다.

**Play로 확인**

- Given 오늘 아직 받지 않은 계정일 때, When 로그인해서 GameScene에 들어오면, Then 출석 창이 자동으로 열려 있다.
- Given 오늘 이미 받은 계정일 때, When 로그인해서 GameScene에 들어오면, Then 출석 창은 닫혀 있고 HUD 버튼으로 열 수 있다.
- Given 자동으로 열린 창에서 보상을 받았을 때, When 창을 보면, Then 창은 열린 채로 남고 `ClaimButton`은 누를 수 없다.
- Given 출석 창이 닫힌 채 게임을 켜 두고 자정이 지났을 때, When 기다리면, Then 창은 자동으로 열리지 않는다. When HUD 버튼으로 창을 열면, Then 새 날의 칸을 받을 수 있다.

---

## 성공 기준과 이슈의 연결

| 성공 기준 | 이슈 |
| --- | --- |
| S1 자동 열기 | 5 |
| S2 버튼으로 열고 닫기 | 1 |
| S3 수령하면 재화가 늘고 HUD가 바뀜 | 2 |
| S4 같은 날 두 번 받지 않음, 연타 방지 | 2 |
| S5 건너뛰어도 이어 받음 | 2 |
| S6 7일차와 새 주기 | 3 |
| S7 시계 역행 막기 | 2 |
| S8 껐다 켜도 유지, 계정마다 따로 | 4 |
| S9 깨진 값은 처음부터 | 4 |
| S10 `spec-fixed.md` 8장 경계 테스트 통과 | 1~4 |
