# 이슈 2. 오늘 보상 받기

`issues.md`의 이슈 2를 구현하기 전에 정한 시그니처와 테스트 시나리오다. 규칙과 수치는 `spec-fixed.md`가 기준이다.

## 1. 시그니처

### 1.1 파일

| 파일 자리 | 타입 | 하는 일 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs` | `readonly struct` | 받은 칸 수와 마지막 받은 날짜를 묶고, 오늘 받을 수 있는지 판단하고, 받은 뒤의 새 값을 만든다 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IClock.cs` | `interface` | 오늘 날짜를 돌려주는 시계 약속 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/DeviceClock.cs` | `class : IClock` | 기기 현지 날짜(`DateTime.Now.Date`)를 돌려준다 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | `SingletonBehaviour<AttendanceManager>` | 출석 상태·시계·보상 표를 들고, 받을 수 있는지 알려 주고, 받으면 상태를 바꾸고 이벤트로 알린다 |
| `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceRewardUseCase.cs` | `class` | 재확인 → 보상 구하기 → 출석 기록 → 재화 지급의 순서를 맡는다 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | `MonoBehaviour` (고침) | `ClaimButton`·`MessageText` 연결, `OnAttendanceChanged` 구독, 보상 표를 매니저에서 읽도록 바꾼다 |
| `Assets/00_Scene/GameScene.unity` | 씬 (사람이 Unity Editor에서) | `--- Manager ---` 아래에 `AttendanceManager`를 두고 보상 표를 연결한다 |

### 1.2 멤버

```csharp
// 4.Domain/IClock.cs
public interface IClock
{
    // 오늘 날짜 (시각 없음)
    DateTime Today { get; }
}
```

```csharp
// 5.Repository/DeviceClock.cs
public class DeviceClock : IClock
{
    // DateTime.Now.Date
    public DateTime Today { get; }
}
```

```csharp
// 4.Domain/AttendanceRecord.cs
public readonly struct AttendanceRecord
{
    // 받은 칸 수 (0~AttendanceRewardTableSO.DayCount)
    public int ClaimedCount { get; }

    // 마지막으로 받은 날짜. 한 번도 받지 않았으면 null
    public DateTime? LastClaimDate { get; }

    // 다음에 받을 칸의 일차 (칸 수 + 1). 7칸 상태의 처리는 이슈 3에서 정한다
    public int NextDay { get; }

    // 칸 수와 날짜가 맞는지 검사한다
    public AttendanceRecord(int claimedCount, DateTime? lastClaimDate);

    // 받을 수 있음 = 한 번도 받은 적 없음 또는 today.Date > 마지막 날짜.Date
    public bool CanClaim(DateTime today);

    // 받은 뒤의 새 값(칸 수 + 1, 마지막 날짜 today.Date)을 돌려준다. 원래 값은 바뀌지 않는다
    public AttendanceRecord Claim(DateTime today);
}
```

```csharp
// 3.Manager/AttendanceManager.cs
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private IClock _clock;
    private AttendanceRecord _record;

    // 출석 상태가 바뀌면 구독자에게 알린다
    public event Action OnAttendanceChanged;

    // 지금 시계로 오늘 받을 수 있는지 (저장하지 않고 읽을 때마다 계산)
    public bool CanClaimToday { get; }

    // 다음에 받을 칸의 일차
    public int NextDay { get; }

    // 다음에 받을 칸의 보상
    public Currency NextReward { get; }

    // 일차(1~7)의 보상
    public Currency GetReward(int day);

    // 받을 수 있으면 상태를 바꾸고 알린 뒤 true, 아니면 아무것도 바꾸지 않고 false
    public bool TryClaim();

    // base.Awake() 뒤에 보상 표를 검사하고 DeviceClock을 만든다
    protected override void Awake();
}
```

```csharp
// 2.UseCase/ClaimAttendanceRewardUseCase.cs
public class ClaimAttendanceRewardUseCase
{
    // AttendanceManager.CanClaimToday
    public bool CanExecute();

    // 재확인 → 보상 먼저 구하기 → TryClaim → CurrencyManager.Add. 불가능하면 아무것도 바꾸지 않고 false
    public bool Execute();
}
```

```csharp
// UI/Attendance/UI_AttendancePopup.cs (이슈 1에서 고치는 부분만)
[SerializeField] private Button _claimButton;              // ClaimButton
[SerializeField] private TextMeshProUGUI _messageText;     // MessageText
// _rewardTable 필드는 지우고 AttendanceManager.GetReward로 칸을 채운다
// Start에서 OnAttendanceChanged 구독, OnDestroy에서 Instance null 확인 후 해제
// 창을 열 때와 OnAttendanceChanged를 받을 때 ClaimButton 활성 여부와 MessageText를 다시 정한다
//   받을 수 있음: "오늘 출석 보상을 받으세요." / 받을 수 없음: "내일 다시 오세요."
```

### 1.3 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `AttendanceRecord` 생성자 | 칸 수가 0~7 밖(-1, 8 등) | `ArgumentOutOfRangeException` |
| `AttendanceRecord` 생성자 | 칸 수가 0인데 날짜가 있음 | `ArgumentException` |
| `AttendanceRecord` 생성자 | 칸 수가 1 이상인데 날짜가 없음 | `ArgumentException` |
| `AttendanceRecord.Claim` | 오늘 받을 수 없음(이미 받음, 시계 역행) | `InvalidOperationException` |
| `AttendanceRecord.CanClaim` | 받을 수 없는 경우 | 예외 없이 `false` |
| `AttendanceManager.TryClaim` | 오늘 받을 수 없음 | 상태를 바꾸지 않고 `false` |
| `AttendanceManager.Awake` | `_rewardTable`이 연결되지 않음 | `InvalidOperationException` |
| `AttendanceManager.Awake` | 보상 표가 7칸이 아님 | `AttendanceRewardTableSO.Validate`의 `InvalidOperationException` |
| `ClaimAttendanceRewardUseCase.Execute` | `CanExecute`가 `false` | 아무것도 바꾸지 않고 `false` |

`AttendanceRecord`만 EditMode 테스트로 확인한다. 매니저·유스케이스·UI는 싱글톤과 씬이 필요해 Play로 확인한다.

### 1.4 정한 것

- `AttendanceRecord`는 마지막 날짜를 만든 그대로 들고, `CanClaim`과 `Claim`에서 `.Date`로 날짜만 비교한다. `Claim`은 `today.Date`를 마지막 날짜로 둔다(`spec-fixed.md` 1.2).
- 이 이슈의 `NextDay`·`Claim`은 칸 수가 0~6일 때만 다룬다. 7칸 상태(새 주기, 7 → 1)는 이슈 3 범위라 이 이슈 시나리오에 넣지 않는다.
- 이 이슈에서 `AttendanceManager.Awake`는 저장소와 로그인 이메일을 쓰지 않는다(이슈 4 범위). 진행은 메모리에만 있다.
- 기기 시계 구현 이름은 `DeviceClock`이다(`spec-fixed.md` 7장의 "기기 시계 구현").
- 칸 수가 범위 밖이면 `ArgumentOutOfRangeException`, 칸 수와 날짜가 짝이 안 맞으면 `ArgumentException`이다(`Upgrade` 생성자의 `ArgumentOutOfRangeException` 방식, 상태 불일치는 .NET 인자 검사 관례).
- 받을 수 없을 때 `Claim`은 `InvalidOperationException`이다(`issues.md`: 호출하는 쪽이 먼저 확인해야 한다). 매니저의 `TryClaim`은 기존 `Try…` 패턴대로 `bool`을 돌려준다.

## 2. 테스트 시나리오

테스트의 날짜는 오늘을 2026-12-08로 둔다.

### 2.1 정상

- [x] [정상] `AttendanceRecord.CanClaim` — 0칸·날짜 없음이면 `true`를 돌려준다
- [x] [정상] `AttendanceRecord.NextDay` — 0칸이면 1이다
- [x] [정상] `AttendanceRecord.Claim` — 0칸에 오늘(2026-12-08)로 부르면 칸 수 1, 마지막 날짜 2026-12-08인 새 값을 돌려준다
- [x] [정상] `AttendanceRecord.Claim` — 0칸에 부른 뒤에도 원래 값은 0칸·날짜 없음 그대로다
- [x] [정상] `AttendanceRecord.CanClaim` — 마지막 날짜가 오늘(2026-12-08)이면 `false`를 돌려준다
- [x] [정상] `AttendanceRecord.Claim` — 3칸·마지막 날짜 2026-12-03(오늘보다 5일 전)에 오늘로 부르면 칸 수 4, 마지막 날짜 2026-12-08이다(누적)
- [x] [정상] `AttendanceRecord.NextDay` — 3칸이면 4다
- [x] [정상] `AttendanceRecord.CanClaim` — 마지막 날짜가 2026-12-07 23:59일 때 2026-12-08 00:01로 물으면 `true`다
- [x] [정상] `AttendanceRecord` 생성자 — 3칸·2026-12-08을 넣으면 `ClaimedCount` 3, `LastClaimDate` 2026-12-08이다

### 2.2 경계

- [x] [경계] `AttendanceRecord.CanClaim` — 마지막 날짜가 어제(2026-12-07)이면 `true`다
- [x] [경계] `AttendanceRecord.CanClaim` — 마지막 날짜가 2026-12-08 00:00이고 오늘이 2026-12-08 23:59이면 `false`다(시각은 보지 않는다)
- [x] [경계] `AttendanceRecord.CanClaim` — 마지막 날짜가 내일(2026-12-09)이면 `false`다(시계 역행)
- [x] [경계] `AttendanceRecord.Claim` — 오늘이 2026-12-08 15:30이면 마지막 날짜가 2026-12-08 00:00이 된다
- [x] [경계] `AttendanceRecord` 생성자 — 0칸·날짜 없음이면 예외 없이 만들어진다
- [x] [경계] `AttendanceRecord` 생성자 — 7칸·날짜 있음이면 예외 없이 만들어진다
- [x] [경계] `AttendanceRecord` 생성자 — 칸 수 -1(날짜 있음)이면 `ArgumentOutOfRangeException`이 난다
- [x] [경계] `AttendanceRecord` 생성자 — 칸 수 8(날짜 있음)이면 `ArgumentOutOfRangeException`이 난다
- [x] [경계] `AttendanceRecord` 기본값 — `default(AttendanceRecord)`는 `ClaimedCount` 0이고 `CanClaim`이 `true`다

### 2.3 예외

- [x] [예외] `AttendanceRecord` 생성자 — 0칸인데 날짜(2026-12-08)가 있으면 `ArgumentException`이 난다
- [x] [예외] `AttendanceRecord` 생성자 — 1칸인데 날짜가 없으면 `ArgumentException`이 난다
- [x] [예외] `AttendanceRecord` 생성자 — 7칸인데 날짜가 없으면 `ArgumentException`이 난다
- [x] [예외] `AttendanceRecord.Claim` — 마지막 날짜가 오늘이면 `InvalidOperationException`이 난다
- [x] [예외] `AttendanceRecord.Claim` — 마지막 날짜가 내일(시계 역행)이면 `InvalidOperationException`이 난다

## 3. 완료 조건 대조

| 완료 조건 (EditMode 테스트로 확인) | 다루는 시나리오 |
| --- | --- |
| 0칸이면 오늘 받을 수 있고 다음 칸은 1일차다 | 2.1 `CanClaim` 0칸, 2.1 `NextDay` 0칸 |
| 0칸에서 오늘 받으면 칸 수 1·마지막 날짜 오늘인 새 값이 나오고 원래 값은 그대로다 | 2.1 `Claim` 0칸, 2.1 `Claim` 원래 값 불변 |
| 오늘 이미 받았으면 받을 수 없다 | 2.1 `CanClaim` 마지막 날짜 오늘 |
| 3칸·5일 전이면 오늘 받아 칸 수 4가 된다(누적) | 2.1 `Claim` 3칸, 2.1 `NextDay` 3칸 |
| 마지막으로 받은 날이 오늘보다 뒤이면 받을 수 없다 | 2.2 `CanClaim` 내일 |
| 어제 23:59, 오늘 0:01이면 받을 수 있다 | 2.1 `CanClaim` 23:59 → 00:01 |
| 칸 수가 0~7 밖이거나 칸 수와 날짜가 짝이 안 맞으면 만들 때 예외가 난다 | 2.2 생성자 -1·8, 2.3 생성자 짝 불일치 3종 |
| 받을 수 없는 상태에서 `Claim(today)`을 부르면 예외가 난다 | 2.3 `Claim` 오늘 이미 받음·시계 역행 |
| 완료 조건 밖에서 더한 시나리오 | 2.1 생성자 3칸, 2.2 `CanClaim` 어제·같은 날 시각 다름, 2.2 `Claim` 시각 포함 오늘, 2.2 생성자 0칸·7칸 경계, 2.2 `default` |

## 4. Play로 확인

- [ ] Given 출석 창을 열었고 오늘 아직 받지 않았을 때, When [보상 수령]을 누르면, Then 1일차 보상(100 골드)이 더해지고 HUD의 골드 표시가 바로 바뀐다.
- [ ] Given 오늘 보상을 받았을 때, When 창을 보면, Then `ClaimButton`은 누를 수 없고 `MessageText`는 "내일 다시 오세요."다.
- [ ] Given 오늘 보상을 받았을 때, When 창을 닫았다 다시 열면, Then 여전히 받을 수 없다.
- [ ] Given 오늘 아직 받지 않았을 때, When [보상 수령]을 빠르게 여러 번 누르면, Then 보상은 한 번만 더해진다.
- [ ] Given 출석 창이 열려 있고 오늘 아직 받지 않았을 때, When 창을 보면, Then `MessageText`는 "오늘 출석 보상을 받으세요."다.

## 자율 루프 STOP

### 2026-12-08 커밋

- 이유: 이번 이슈 밖의 변경: Docs/harness-flow.excalidraw
- 마지막 결과: 시나리오 23개, Red 23개 실패, Green 1번째 시도 새 23/23·기존 44/44 통과, 검증 EditMode 8/8 충족, Refactor 고침 0(테스트 67/67)
- 지금 상태: Refactor 까지 끝남, 커밋하지 않음
- 다음에 사람이 할 일: Docs/harness-flow.excalidraw를 따로 커밋하거나 치운 뒤, 이슈 2 파일(구현, 테스트, issue-2.md)만 커밋한다. 이어서 /tdd-auto-loop attendance 3-5를 부른다.
