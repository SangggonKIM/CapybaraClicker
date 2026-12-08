# 출석체크 확정 스펙

`spec-original.md`(기능 정의서)를 바탕으로 질문과 답을 거쳐 확정한 스펙이다. 구현은 이 문서를 따른다.

## 1. 출석 규칙

### 1.1 누적 출석

- 출석은 누적 방식이다. 하루를 빠뜨려도 1일차로 돌아가지 않고 멈춘 칸에서 이어간다.
- 하루에 한 칸만 받을 수 있다.
- 7일차를 받은 다음 날은 1일차부터 다시 시작한다.

### 1.2 날짜 기준

- "하루"는 기기의 현지 날짜(`DateTime.Now.Date`)로 정한다. 현지 자정에 날짜가 바뀐다.
- 시계는 `IClock` 인터페이스 뒤에 둔다. 도메인은 오늘 날짜를 매개변수로만 받고, 기기 시계 구현은 바깥에서 넣는다.
- 날짜는 시각 없이 날짜만 비교한다.
- 기기 시계를 앞으로 돌리는 조작은 이번 범위에서 막지 않는다. 게임 서버 저장이 붙을 때 `IClock` 구현을 서버 시각으로 바꿔 막는다.

### 1.3 수령 가능 판단

```
받을 수 있음 = 한 번도 받은 적 없음  또는  오늘 > 마지막으로 받은 날짜
```

- `!=`가 아니라 `>`로 비교한다. 같은 날 다시 받기와 시계를 뒤로 돌린 경우를 함께 막는다.
- "받을 수 있음"은 저장하지 않는다. 창을 열 때와 수령 버튼을 누를 때마다 시계를 읽어 다시 계산한다.

### 1.4 칸 수와 주기

- 저장하는 칸 수(받은 칸 수)의 범위는 0~7이다. 0은 한 번도 받지 않은 상태다.
- 다음에 받을 칸: `칸 수 == 7 ? 1일차 : 칸 수 + 1`
- 7일차를 받은 날은 칸 수 7을 그대로 저장한다. 그날 창을 열면 일곱 칸이 모두 "받음"으로 보인다.
- 다음 날 받을 수 있게 되면 칸 수가 7인 상태를 새 주기로 보고, 일곱 칸을 모두 "아직"으로 그리고 1일차를 "오늘 받을 칸"으로 그린다. 1일차를 받으면 칸 수는 1이 된다.

## 2. 데이터

### 2.1 보상 표 (기획 값)

- `AttendanceRewardTableSO`(ScriptableObject) 에셋을 `Assets/07_Data`에 둔다. `UpgradeSpecTableSO`와 같은 방식이다.
- 칸 하나는 `[Serializable] AttendanceReward`이고 `CurrencyType`과 금액을 담는다. 도메인에서 쓸 때 `Currency` 값 객체로 바꾼다(음수·NaN·`Count` 검증은 `Currency` 생성자에 맡긴다).
- 표는 딱 7칸이어야 한다. 도메인에서 표를 받을 때 검사해 기획 실수를 바로 드러낸다.
- UI는 이 표를 읽어 칸마다 `Day`, `Amount` 글자와 아이콘을 채운다. 프리팹에 적힌 글자를 그대로 믿지 않는다.

| 칸 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 보상 | 100 골드 | 100 골드 | 5 젬 | 100 골드 | 100 골드 | 5 젬 | 5 젬 |

### 2.2 출석 상태

- 계정마다 저장하는 상태는 **받은 칸 수**와 **마지막으로 받은 날짜** 두 개뿐이다.
- 두 값을 `AttendanceRecord` 값 객체로 묶는다. 생성자에서 두 값이 맞는지 검사한다.
  - 칸 수는 0~7이다.
  - 칸 수가 0이면 날짜가 없고, 1 이상이면 날짜가 있다.

## 3. 저장

- `IAttendanceRepository`(`4.Domain`)와 `PlayerPrefsAttendanceRepository`(`5.Repository`)로 나눈다. 매니저는 인터페이스 타입으로만 들고, 구현체는 매니저 `Awake`에서 만든다.
- 키는 계정마다 따로 둔다.
  - `{이메일}_Attendance_ClaimedCount`
  - `{이메일}_Attendance_LastClaimDate`
- 날짜는 `"yyyy-MM-dd"` 형식과 `CultureInfo.InvariantCulture`로 저장하고 읽는다.
- 저장 순서: 날짜를 먼저, 칸 수를 나중에 기록하고 `PlayerPrefs.Save()`는 마지막에 한 번 부른다. 중간에 꺼지면 보상을 두 번 받는 쪽이 아니라 못 받는 쪽으로 실패하게 하기 위해서다.
- 저장된 값이 없거나, 읽을 수 없거나, 칸 수가 0~7을 벗어나거나, 칸 수와 날짜가 맞지 않으면 예외 없이 "한 번도 받은 적 없음"(0칸, 날짜 없음)을 돌려준다.
- 게임 서버 저장은 나중에 저장소 구현체를 바꿔 붙인다.

## 4. 수령 처리

- [보상 수령]은 `ClaimAttendanceRewardUseCase`(`2.UseCase`)가 맡는다. `CanExecute`로 가능 여부를, `Execute`로 실행을 나눈다.
- `Execute` 순서
  1. `CanExecute`를 다시 확인한다. 불가능하면 아무것도 바꾸지 않고 `false`를 돌려준다.
  2. `AttendanceManager`에 출석을 기록하고 저장한다.
  3. 그 칸의 보상을 `CurrencyManager.Add`로 지급한다.
  4. `true`를 돌려준다. 화면 갱신은 매니저 이벤트로 퍼진다.
- 출석 기록을 재화 지급보다 먼저 한다. 반대 순서면 둘 사이에 앱을 강제 종료하는 방법으로 보상을 여러 번 받을 수 있다.
- 버튼 연타는 1단계의 재확인으로 막는다. UI에서 버튼을 꺼 두는 것은 보이는 상태일 뿐이고, 실제로 막는 것은 유스케이스다.

## 5. 화면 흐름

### 5.1 창 열기

- GameScene에 들어왔을 때 오늘 받을 수 있으면 출석 창(`UI_AttendancePopup`)을 자동으로 연다. 판단은 UI의 `Start`에서 매니저 값을 읽어 한다.
- 그 밖에는 HUD의 `AttendanceButton`을 눌러 연다.
- 창은 `CloseButton`으로 닫는다.

### 5.2 받은 뒤

- 창은 열어 둔다.
- 받은 칸은 "받음" 상태로 바뀌고, `ClaimButton`은 누를 수 없게 된다.
- `MessageText`는 받을 수 있을 때 "오늘 출석 보상을 받으세요."(프리팹 글자 그대로), 받은 뒤에는 "내일 다시 오세요."로 바꾼다.

### 5.3 칸 상태

| 상태 | 해당 칸 | 켤 오브젝트 |
| --- | --- | --- |
| 받음 | 이번 주기에 이미 받은 칸 | `DoneCover`, `Check` |
| 오늘 받을 칸 | 다음 칸, 그리고 오늘 아직 받지 않았을 때 | `Highlight`, `ReadyBg` |
| 아직 | 그 밖의 칸 | 없음 |

- 오늘 이미 받았다면 다음 칸은 "아직"으로 보인다.
- `ReadyGlow`, `Sparkle`, `Confetti`, `FxRays`, `FxGlow` 같은 연출 오브젝트는 이번 범위에서 건드리지 않는다.

### 5.4 자정을 넘길 때

- 게임을 켠 채 자정이 지나도 자동으로 상태를 바꾸거나 창을 다시 열지 않는다. `Update`에서 시계를 계속 보지 않는다.
- 다음에 창을 열거나 `ClaimButton`을 누를 때 다시 판단한다.
- 창이 열린 채 자정을 넘기면 창을 닫았다 열어야 새 날이 반영된다. 이번 범위에서 받아들인다.
- 앱이 백그라운드에서 돌아올 때 다시 판단하는 것은 이번 범위에 넣지 않는다.

## 6. 계정과 배치

- `AttendanceManager`는 `SingletonBehaviour<AttendanceManager>`를 상속한다.
- `Awake`에서 `AccountManager.Instance.Email`을 읽어 저장소를 만든다. 이메일이 비어 있으면 `CurrencyManager`, `UpgradeManager`처럼 `LoginScene`을 연다.
  - `outgame.md`의 "매니저끼리 서로 참조하지 않는다"와 어긋나지만, 기존 두 매니저와 같은 방식을 따른다. 세 매니저를 함께 바꾸는 일은 따로 리팩터링으로 나눈다.
- GameScene의 `--- Manager ---` 아래에 두고 `DontDestroyOnLoad`는 쓰지 않는다. 다른 계정으로 들어오면 GameScene이 새로 열리면서 새 이메일로 다시 만들어진다.
- 상태가 바뀌면 `event Action`(예: `OnAttendanceChanged`)으로 알린다. UI는 `Start`에서 구독하고 `OnDestroy`에서 `Instance`가 null인지 확인한 뒤 해제한다.

## 7. 파일 배치

| 계층 | 위치 | 내용 |
| --- | --- | --- |
| UseCase | `Assets/01_Script/Outgame/Attendance/2.UseCase` | `ClaimAttendanceRewardUseCase` |
| Manager | `Assets/01_Script/Outgame/Attendance/3.Manager` | `AttendanceManager` |
| Domain | `Assets/01_Script/Outgame/Attendance/4.Domain` | `AttendanceRecord`, `AttendanceReward`, `AttendanceRewardTableSO`, `IAttendanceRepository`, `IClock`, 수령 가능·다음 칸·칸 상태 판단 규칙 |
| Repository | `Assets/01_Script/Outgame/Attendance/5.Repository` | `PlayerPrefsAttendanceRepository`, 기기 시계 구현 |
| UI | `Assets/01_Script/UI/Attendance` | `UI_AttendancePopup`, `UI_AttendanceSlot` |
| 기획 값 | `Assets/07_Data` | 보상 표 에셋 |
| 테스트 | `Assets/01_Script/Tests/Editor/Attendance` | EditMode 테스트 |

## 8. 테스트할 경계

- 처음(0칸)에는 받을 수 있고, 다음 칸은 1일차다.
- 같은 날 다시 받을 수 없다.
- 하루 이상 건너뛰어도 멈춘 칸 다음부터 받는다.
- 오늘이 마지막으로 받은 날보다 이르면(시계 역행) 받을 수 없다.
- 6 → 7 → 1: 7일차를 받은 날은 일곱 칸 모두 받음, 다음 날은 1일차가 오늘 받을 칸이다.
- 보상 표가 7칸이 아니면 거부한다.
- `AttendanceRecord`는 칸 수 0~7 밖이나 칸 수와 날짜가 맞지 않는 값을 거부한다.
- 저장소는 깨진 값을 "한 번도 받은 적 없음"으로 읽는다.
