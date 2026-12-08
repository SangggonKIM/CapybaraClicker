# 이슈 5. 들어오면 출석 창 자동으로 열기

`issues.md`의 이슈 5를 구현하기 전에 정한 시그니처와 Play 확인 목록이다. 규칙과 수치는 `spec-fixed.md`가 기준이다. 이 이슈는 화면 동작만 더하므로 EditMode 테스트 시나리오는 없다.

## 1. 시그니처

### 1.1 파일

| 파일 자리 | 타입 | 하는 일 |
| --- | --- | --- |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | `MonoBehaviour` (고침) | `Start`에서 `AttendanceManager.Instance.CanClaimToday`를 읽어 참이면 창을 연다 |

새 타입과 새 public 멤버는 없다.

### 1.2 멤버

```csharp
// UI/Attendance/UI_AttendancePopup.cs (이슈 5에서 고치는 부분만)
// Start: 기존 4단계(Refresh, Close로 닫힌 상태 시작) 뒤에
//        5단계: AttendanceManager.Instance.CanClaimToday가 참이면 Open()을 부른다
```

### 1.3 실패하는 경우

새로 생기는 실패 경로는 없다. `Start`의 Inspector 연결 검사와 매니저 `Awake`의 이메일 검사는 이슈 1, 4에서 이미 정했다.

### 1.4 정한 것

- 자동 열기는 `Start` 끝에서 한 번만 판단한다. 근거: `issues.md` 이슈 5(`Start`에서 `CanClaimToday`를 읽어 참이면 창을 연다), 「이번에 하지 않는 것」(자정·백그라운드 복귀 때 다시 열지 않음).
- 닫힌 상태로 시작하는 기존 `Close()` 뒤에 `Open()`을 부른다. 근거: 기존 `Start`가 마지막에 `Close()`로 닫힌 상태를 만들며, `Open()`은 `Refresh()`를 다시 부른 뒤 보이게 한다.
- 받을 수 있는지의 판단은 새로 쓰지 않고 `AttendanceManager.CanClaimToday`를 그대로 읽는다. 근거: 이슈 2의 `AttendanceRecord.CanClaim` EditMode 테스트가 이미 판단을 확인한다.
- 받은 뒤 창을 닫지 않는다. 근거: 이슈 3의 `OnAttendanceChanged` → `Refresh`는 창을 열어 둔 채 다시 그리기만 한다.
- 새 EditMode 테스트는 없다. 근거: `issues.md` 이슈 5 「EditMode 테스트로 확인」.

## 2. 테스트 시나리오

없음. `issues.md` 이슈 5의 EditMode 완료 조건이 "새 EditMode 테스트는 없다"이다.

## 3. 완료 조건 대조

| 완료 조건 | 확인 방법 |
| --- | --- |
| EditMode: 새 테스트 없음(판단은 이슈 2 `CanClaim` 테스트가 확인) | 해당 없음 |
| Play: 아직 받지 않은 계정이면 자동으로 열림 | 4절 1번 |
| Play: 이미 받은 계정이면 닫혀 있고 HUD 버튼으로 열림 | 4절 2번 |
| Play: 자동으로 열린 창에서 받아도 열린 채, `ClaimButton` 비활성 | 4절 3번 |
| Play: 자정이 지나도 자동으로 열리지 않고, 버튼으로 열면 새 날 칸을 받을 수 있음 | 4절 4번 |

## 4. Play로 확인

- [ ] Given 오늘 아직 받지 않은 계정일 때, When 로그인해서 GameScene에 들어오면, Then 출석 창이 자동으로 열려 있다.
- [ ] Given 오늘 이미 받은 계정일 때, When 로그인해서 GameScene에 들어오면, Then 출석 창은 닫혀 있고 HUD 버튼으로 열 수 있다.
- [ ] Given 자동으로 열린 창에서 보상을 받았을 때, When 창을 보면, Then 창은 열린 채로 남고 `ClaimButton`은 누를 수 없다.
- [ ] Given 출석 창이 닫힌 채 게임을 켜 두고 자정이 지났을 때, When 기다리면, Then 창은 자동으로 열리지 않는다. When HUD 버튼으로 창을 열면, Then 새 날의 칸을 받을 수 있다.
