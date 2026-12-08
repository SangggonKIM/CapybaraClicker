# 이슈 3. 칸 상태와 7일 주기 보기

`issues.md`의 이슈 3을 구현하기 전에 정한 시그니처와 테스트 시나리오다. 규칙과 수치는 `spec-fixed.md`가 기준이다.

## 1. 시그니처

### 1.1 파일

| 파일 자리 | 타입 | 하는 일 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceSlotState.cs` | `enum` | 칸 상태 세 가지(받음, 오늘 받을 칸, 아직) |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs` | `readonly struct` (고침) | `NextDay`가 7칸이면 1을 돌려주고, `Claim`이 7칸 상태에서 칸 수 1을 만들고, `GetSlotState`가 칸 상태를 판단한다 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | `SingletonBehaviour<AttendanceManager>` (고침) | 지금 시계로 칸 상태를 알려 주는 `GetSlotState(day)`를 더한다 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` | `MonoBehaviour` (고침) | 상태에 따라 `DoneCover`·`Check`, `Highlight`·`ReadyBg`를 켜고 끈다 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | `MonoBehaviour` (고침) | 창을 열 때와 `OnAttendanceChanged`를 받을 때 칸 상태를 다시 그린다 |
| `Assets/02_Prefab/UI/UI_AttendancePopup.prefab` | 프리팹 (사람이 Unity Editor에서) | `UI_AttendanceSlot`의 `DoneCover`·`Check`·`Highlight`·`ReadyBg` 연결 |

### 1.2 멤버

```csharp
// 4.Domain/AttendanceSlotState.cs
public enum AttendanceSlotState
{
    // 받음: 이번 주기에 이미 받은 칸
    Claimed,

    // 오늘 받을 칸: 다음 칸이고 오늘 아직 받지 않음
    Ready,

    // 아직: 그 밖의 칸
    Pending
}
```

```csharp
// 4.Domain/AttendanceRecord.cs (이슈 3에서 고치는 부분만)
public readonly struct AttendanceRecord
{
    // 다음에 받을 칸의 일차: 칸 수 == 7 ? 1 : 칸 수 + 1
    public int NextDay { get; }

    // 받은 뒤의 새 값(칸 수 = NextDay, 마지막 날짜 today.Date)을 돌려준다. 7칸 상태에서는 칸 수 1이 된다
    public AttendanceRecord Claim(DateTime today);

    // 일차(1~7)의 칸 상태를 today 기준으로 돌려준다
    //   7칸이고 오늘 받을 수 있음(새 주기): 1일차 Ready, 나머지 Pending
    //   7칸이고 오늘 받을 수 없음: 일곱 칸 모두 Claimed
    //   그 밖: day <= 칸 수 Claimed, day == 칸 수 + 1 이고 오늘 받을 수 있음 Ready, 나머지 Pending
    public AttendanceSlotState GetSlotState(int day, DateTime today);
}
```

```csharp
// 3.Manager/AttendanceManager.cs (이슈 3에서 더하는 부분만)
// 지금 시계(_clock.Today)로 일차(1~7)의 칸 상태를 돌려준다
public AttendanceSlotState GetSlotState(int day);
```

```csharp
// UI/Attendance/UI_AttendanceSlot.cs (이슈 3에서 더하는 부분만)
[SerializeField] private GameObject _doneCover;   // DoneCover
[SerializeField] private GameObject _check;       // Check
[SerializeField] private GameObject _highlight;   // Highlight
[SerializeField] private GameObject _readyBg;     // ReadyBg

// 상태에 따라 오브젝트를 켜고 끈다: Claimed는 DoneCover·Check, Ready는 Highlight·ReadyBg, Pending은 모두 끈다
public void SetState(AttendanceSlotState state);
```

```csharp
// UI/Attendance/UI_AttendancePopup.cs (이슈 3에서 더하는 부분만)
// 창을 열 때와 OnAttendanceChanged를 받을 때 7칸에 AttendanceManager.GetSlotState(day)를 넣어 다시 그린다
```

### 1.3 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `AttendanceRecord.GetSlotState` | 일차가 1~7 밖(0, 8, -1) | `ArgumentOutOfRangeException` |
| `AttendanceRecord.Claim` | 오늘 받을 수 없음(7칸을 오늘 받은 상태 포함) | `InvalidOperationException` (이슈 2와 같음) |
| `AttendanceRecord.NextDay` | — | 예외 없음 |
| `AttendanceManager.GetSlotState` | 일차가 1~7 밖 | `AttendanceRecord.GetSlotState`의 `ArgumentOutOfRangeException` |

`AttendanceRecord`만 EditMode 테스트로 확인한다. 매니저·UI는 싱글톤과 씬이 필요해 Play로 확인한다.

### 1.4 정한 것

- enum 이름은 `AttendanceSlotState`, 값은 `Claimed`·`Ready`·`Pending`이다. 근거: `issues.md`의 "칸 상태", 이미 쓰는 `ClaimedCount`·`Claim`, 프리팹 오브젝트 이름 `ReadyBg`.
- 일차가 범위 밖이면 `ArgumentOutOfRangeException`이다. 근거: `AttendanceManager.GetReward`와 `AttendanceRecord` 생성자의 기존 방식.
- 날짜는 이슈 2와 같이 `.Date`로 날짜만 비교한다. 오늘을 매개변수로 받아 도메인이 시계를 모르게 한다(`spec-fixed.md` 1.2).
- 7칸을 받은 날 `NextDay`는 1을 돌려준다(`spec-fixed.md` 1.4의 공식 그대로). 그날 칸 상태는 `GetSlotState`가 모두 `Claimed`로 판단하므로 화면에는 영향이 없다.
- 7칸 상태에서 시계가 역행한 경우(마지막 날짜가 오늘보다 뒤)는 오늘 받을 수 없으므로 일곱 칸 모두 `Claimed`다(`spec-fixed.md` 1.3의 `>` 비교).
- 연출 오브젝트(`ReadyGlow`, `Sparkle`, `Confetti`, `FxRays`, `FxGlow`)는 건드리지 않는다.

## 2. 테스트 시나리오

테스트의 날짜는 오늘을 2026-12-08로 둔다.

### 2.1 정상

- [ ] [정상] `AttendanceRecord.GetSlotState` — 2칸·마지막 날짜 2026-12-07(오늘 아직 받지 않음)이면 1일차는 `Claimed`다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 2칸·마지막 날짜 2026-12-07이면 2일차는 `Claimed`다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 2칸·마지막 날짜 2026-12-07이면 3일차는 `Ready`다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 2칸·마지막 날짜 2026-12-07이면 4일차와 7일차는 `Pending`이다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 2칸·마지막 날짜 2026-12-08(오늘 이미 받음)이면 1·2일차는 `Claimed`다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 2칸·마지막 날짜 2026-12-08이면 3일차는 `Pending`이다(오늘 받았으면 다음 칸도 아직)
- [ ] [정상] `AttendanceRecord.GetSlotState` — 2칸·마지막 날짜 2026-12-08이면 4~7일차는 `Pending`이다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 0칸·날짜 없음이면 1일차는 `Ready`다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 0칸·날짜 없음이면 2일차와 7일차는 `Pending`이다
- [ ] [정상] `AttendanceRecord.Claim` — 6칸·마지막 날짜 2026-12-07에 오늘로 부르면 칸 수 7, 마지막 날짜 2026-12-08이다 (이미 동작)
- [ ] [정상] `AttendanceRecord.GetSlotState` — 7칸·마지막 날짜 2026-12-08(7일차를 받은 날)이면 1일차와 7일차 모두 `Claimed`다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 7칸·마지막 날짜 2026-12-08이면 2~6일차도 모두 `Claimed`다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 7칸·마지막 날짜 2026-12-07(7칸을 받은 다음 날)이면 1일차는 `Ready`다
- [ ] [정상] `AttendanceRecord.GetSlotState` — 7칸·마지막 날짜 2026-12-07이면 2일차와 7일차는 `Pending`이다
- [ ] [정상] `AttendanceRecord.NextDay` — 7칸이면 1이다
- [ ] [정상] `AttendanceRecord.Claim` — 7칸·마지막 날짜 2026-12-07에 오늘로 부르면 칸 수 1, 마지막 날짜 2026-12-08인 새 값을 돌려준다
- [ ] [정상] `AttendanceRecord.Claim` — 7칸에 부른 뒤에도 원래 값은 7칸·마지막 날짜 2026-12-07 그대로다

### 2.2 경계

- [ ] [경계] `AttendanceRecord.NextDay` — 6칸이면 7이다 (이미 동작)
- [ ] [경계] `AttendanceRecord.CanClaim` — 7칸·마지막 날짜 2026-12-08이면 `false`다 (이미 동작)
- [ ] [경계] `AttendanceRecord.CanClaim` — 7칸·마지막 날짜 2026-12-07이면 `true`다 (이미 동작)
- [ ] [경계] `AttendanceRecord.GetSlotState` — 6칸·마지막 날짜 2026-12-07이면 7일차는 `Ready`다(마지막 칸)
- [ ] [경계] `AttendanceRecord.GetSlotState` — 6칸·마지막 날짜 2026-12-07이면 6일차는 `Claimed`다
- [ ] [경계] `AttendanceRecord.GetSlotState` — 일차 1과 7은 예외 없이 상태를 돌려준다(범위 안 양 끝, 3칸·마지막 날짜 2026-12-07 기준)
- [ ] [경계] `AttendanceRecord.GetSlotState` — 7칸·마지막 날짜 2026-12-09(시계 역행)이면 일곱 칸 모두 `Claimed`다
- [ ] [경계] `AttendanceRecord.GetSlotState` — 7칸·마지막 날짜 2026-12-07 23:59일 때 오늘 2026-12-08 00:01로 물으면 1일차는 `Ready`다(시각 없이 날짜만 비교)
- [ ] [경계] `AttendanceRecord.GetSlotState` — `default(AttendanceRecord)`이면 1일차는 `Ready`다

### 2.3 예외

- [ ] [예외] `AttendanceRecord.GetSlotState` — 일차 0이면 `ArgumentOutOfRangeException`이 난다
- [ ] [예외] `AttendanceRecord.GetSlotState` — 일차 8이면 `ArgumentOutOfRangeException`이 난다
- [ ] [예외] `AttendanceRecord.GetSlotState` — 일차 -1이면 `ArgumentOutOfRangeException`이 난다
- [ ] [예외] `AttendanceRecord.Claim` — 7칸·마지막 날짜 2026-12-08(7일차를 받은 날)에 오늘로 부르면 `InvalidOperationException`이 난다 (이미 동작)

## 3. 완료 조건 대조

| 완료 조건 (EditMode 테스트로 확인) | 다루는 시나리오 |
| --- | --- |
| 2칸·오늘 아직 안 받음이면 1·2일차 받음, 3일차 오늘 받을 칸, 4~7일차 아직 | 2.1 `GetSlotState` 2칸 미수령 5줄 |
| 2칸·오늘 이미 받음이면 1·2일차 받음, 3~7일차 아직 | 2.1 `GetSlotState` 2칸 수령 3줄 |
| 0칸이면 1일차 오늘 받을 칸, 2~7일차 아직 | 2.1 `GetSlotState` 0칸 2줄 |
| 6칸에서 다음 날 받으면 칸 수 7, 그날 일곱 칸 모두 받음 | 2.1 `Claim` 6칸, 2.1 `GetSlotState` 7칸 오늘 수령 2줄 |
| 7칸을 받은 다음 날 1일차 오늘 받을 칸, 2~7일차 아직 | 2.1 `GetSlotState` 7칸 다음 날 2줄 |
| 7칸을 받은 다음 날 다음 칸은 1일차(보상은 `GetReward(1)`이라 이슈 1·2의 확인으로 충분) | 2.1 `NextDay` 7칸 |
| 7칸을 받은 다음 날 받으면 칸 수 1 | 2.1 `Claim` 7칸 2줄 |
| 일차 0, 8이면 칸 상태 요청에 예외 | 2.3 `GetSlotState` 0·8 |
| 완료 조건 밖에서 더한 시나리오 | 2.2 `NextDay` 6칸, 2.2 `CanClaim` 7칸 2줄, 2.2 `GetSlotState` 6칸 2줄·양 끝·시계 역행·23:59 → 00:01·`default`, 2.3 `GetSlotState` -1, 2.3 `Claim` 7칸 오늘 이미 받음 |

## 4. Play로 확인

- [ ] Given 오늘 아직 받지 않은 처음 상태일 때, When 출석 창을 열면, Then 1일차 칸에만 `Highlight`·`ReadyBg`가 켜져 있다.
- [ ] Given 출석 창이 열려 있을 때, When [보상 수령]을 누르면, Then 창을 닫지 않아도 1일차 칸이 `DoneCover`·`Check`로 바뀌고 강조가 꺼진다.
- [ ] Given 1일차를 받은 뒤 기기 날짜를 하루 뒤로 옮기고 Play를 다시 하지 않은 상태일 때, When 창을 닫았다 다시 열면, Then 2일차 칸이 오늘 받을 칸으로 보이고 [보상 수령]을 누를 수 있다.
