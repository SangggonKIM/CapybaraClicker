# 이슈 4. 출석 진행 저장

`issues.md`의 이슈 4를 구현하기 전에 정한 시그니처와 테스트 시나리오다. 규칙과 수치는 `spec-fixed.md`가 기준이다.

## 1. 시그니처

### 1.1 파일

| 파일 자리 | 타입 | 하는 일 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs` | `interface` | 출석 상태를 불러오고 저장하는 저장소의 약속 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` | `class : IAttendanceRepository` | 이메일별 키로 칸 수와 마지막 날짜를 PlayerPrefs에 저장하고 읽는다. 깨진 값은 0칸으로 읽는다 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | `SingletonBehaviour<AttendanceManager>` (고침) | `Awake`에서 이메일로 저장소를 만들어 상태를 불러오고, 이메일이 없으면 `LoginScene`을 열고, `TryClaim`에서 새 값을 저장한다 |

### 1.2 멤버

```csharp
// 4.Domain/IAttendanceRepository.cs
public interface IAttendanceRepository
{
    // 저장된 출석 상태를 돌려준다. 값이 없거나 깨져 있으면 0칸·날짜 없음을 돌려준다
    AttendanceRecord Load();

    // 출석 상태를 저장한다
    void Save(AttendanceRecord record);
}
```

```csharp
// 5.Repository/PlayerPrefsAttendanceRepository.cs
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 키: {이메일}_Attendance_ClaimedCount, {이메일}_Attendance_LastClaimDate
    // 날짜 형식: "yyyy-MM-dd" + CultureInfo.InvariantCulture
    public PlayerPrefsAttendanceRepository(string email);

    // 두 키를 읽어 AttendanceRecord를 만든다. 읽을 수 없거나 범위 밖이거나 짝이 맞지 않으면 new AttendanceRecord(0, null)
    public AttendanceRecord Load();

    // 날짜 → 칸 수 순서로 기록하고 PlayerPrefs.Save()를 마지막에 한 번 부른다
    public void Save(AttendanceRecord record);
}
```

```csharp
// 3.Manager/AttendanceManager.cs (이슈 4에서 고치는 부분만)
// private IAttendanceRepository _repository;
// Awake: base.Awake() 뒤 보상 표 검사 → 이메일 확인(없으면 경고 로그 + LoginScene, return)
//        → _repository = new PlayerPrefsAttendanceRepository(email) → _record = _repository.Load()
// TryClaim: 상태를 바꾼 뒤 _repository.Save(_record)를 부르고 OnAttendanceChanged를 알린다
```

### 1.3 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `PlayerPrefsAttendanceRepository` 생성자 | 이메일이 null, 빈 문자열, 공백뿐 | `ArgumentException` |
| `PlayerPrefsAttendanceRepository.Load` | 값 없음, 칸 수가 숫자가 아님, 날짜 형식이 아님, 칸 수가 0~7 밖, 칸 수와 날짜 짝이 안 맞음 | 예외 없이 `new AttendanceRecord(0, null)` |
| `PlayerPrefsAttendanceRepository.Save` | — | 예외 없음 |
| `AttendanceManager.Awake` | 로그인한 이메일이 없음 | 경고 로그를 남기고 `LoginScene`을 연다 (Play로 확인) |

`PlayerPrefsAttendanceRepository`만 EditMode 테스트로 확인한다. 매니저는 싱글톤과 씬이 필요해 Play로 확인한다.

### 1.4 정한 것

- 저장소 인터페이스는 `Load()`와 `Save(AttendanceRecord)` 두 개다. 근거: `issues.md` 이슈 4, ADR-7.
- 생성자의 이메일 검사는 `string.IsNullOrWhiteSpace`와 `ArgumentException`이다. 근거: `PlayerPrefsCurrencyRepository`의 기존 방식.
- 키 이름, 날짜 형식, 저장 순서는 `spec-fixed.md` 3장 그대로다.
- 깨진 값 판단은 두 키를 읽은 뒤 `AttendanceRecord` 생성자 검사에 맡기고, 읽기 실패·예외는 0칸으로 돌린다. 근거: ADR-7(예외 없이 "한 번도 받은 적 없음").
- 저장 순서(날짜 → 칸 수)는 EditMode에서 직접 볼 수 없어 테스트하지 않는다. 저장된 두 키의 값만 확인한다.
- 매니저 `Awake`의 이메일 처리는 `CurrencyManager`와 같은 방식이다(`spec-fixed.md` 6장, ADR-11).

## 2. 테스트 시나리오

테스트의 날짜는 2026-12-08을 쓴다. 테스트는 테스트 전용 이메일(예: `test_attendance_A@example.com`)로 만든 키를 쓰고, 끝나면 그 키 두 개를 지운다.

### 2.1 정상

- [ ] [정상] `PlayerPrefsAttendanceRepository.Load` — 테스트 전용 이메일 A로 3칸·2026-12-08을 저장한 뒤 같은 이메일의 새 저장소로 불러오면 칸 수 3, 마지막 날짜 2026-12-08이다
- [ ] [정상] `PlayerPrefsAttendanceRepository.Save` — 3칸·2026-12-08을 저장하면 `{이메일}_Attendance_ClaimedCount` 키에 "3"이 있다
- [ ] [정상] `PlayerPrefsAttendanceRepository.Save` — 3칸·2026-12-08을 저장하면 `{이메일}_Attendance_LastClaimDate` 키에 "2026-12-08"이 있다
- [ ] [정상] `PlayerPrefsAttendanceRepository.Save` — 시각이 붙은 날짜(2026-12-08 23:59)로 만든 값을 저장하면 날짜 키에는 "2026-12-08"만 있다
- [ ] [정상] `PlayerPrefsAttendanceRepository.Save` — 3칸을 저장한 뒤 4칸·2026-12-09를 다시 저장하고 불러오면 4칸·2026-12-09이다(덮어쓰기)
- [ ] [정상] `PlayerPrefsAttendanceRepository.Load` — 이메일 A로 3칸을 저장하고 이메일 B(테스트 전용)의 저장소로 불러오면 0칸·날짜 없음이다(계정마다 따로 저장)
- [ ] [정상] `PlayerPrefsAttendanceRepository.Load` — 문화권을 `ar-SA`로 바꾼 상태에서 3칸·2026-12-08을 저장하고 불러오면 같은 날짜 2026-12-08이 나온다(테스트 뒤 문화권을 되돌린다)
- [ ] [정상] `PlayerPrefsAttendanceRepository.Save` — 문화권을 `ar-SA`로 바꾼 상태에서 3칸·2026-12-08을 저장하면 날짜 키에는 "2026-12-08"이 있다

### 2.2 경계

- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 저장된 값이 없으면(두 키 모두 없음) 예외 없이 0칸·날짜 없음이다
- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 키에 "0", 날짜 키에 없음이 저장되어 있으면 0칸·날짜 없음이다(정상인 0칸)
- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 "7"·날짜 "2026-12-08"이 저장되어 있으면 7칸·2026-12-08이다(최대)
- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 "1"·날짜 "2026-12-08"이 저장되어 있으면 1칸·2026-12-08이다(최소 1칸)
- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 "8"·날짜 "2026-12-08"이 저장되어 있으면 0칸·날짜 없음이다
- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 "-1"·날짜 "2026-12-08"이 저장되어 있으면 0칸·날짜 없음이다
- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 "3"인데 날짜 키가 없으면(또는 빈 문자열) 0칸·날짜 없음이다(짝이 맞지 않음)
- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 키가 없는데 날짜 "2026-12-08"이 저장되어 있으면 0칸·날짜 없음이다(0칸인데 날짜가 있음)
- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 칸 수 "0"인데 날짜 "2026-12-08"이 저장되어 있으면 0칸·날짜 없음이다
- [ ] [경계] `PlayerPrefsAttendanceRepository.Load` — 같은 키를 쓰는 다른 이메일 접두사(예: `a@x.com`과 `ba@x.com`)는 서로 섞이지 않는다

### 2.3 예외

- [ ] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 null이면 `ArgumentException`이 난다
- [ ] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 빈 문자열이면 `ArgumentException`이 난다
- [ ] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 공백뿐("   ")이면 `ArgumentException`이 난다
- [ ] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 키에 숫자가 아닌 글자("abc")가 저장되어 있으면 예외 없이 0칸·날짜 없음이다
- [ ] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수 키에 소수("3.5")가 저장되어 있으면 예외 없이 0칸·날짜 없음이다
- [ ] [예외] `PlayerPrefsAttendanceRepository.Load` — 날짜 키에 `yyyy-MM-dd`가 아닌 글자("not-a-date", "2026/12/08")가 저장되어 있으면 예외 없이 0칸·날짜 없음이다
- [ ] [예외] `PlayerPrefsAttendanceRepository.Load` — 날짜 키에 없는 날짜("2026-13-45")가 저장되어 있으면 예외 없이 0칸·날짜 없음이다

## 3. 완료 조건 대조

| 완료 조건 (EditMode 테스트로 확인) | 다루는 시나리오 |
| --- | --- |
| 3칸·2026-12-08을 저장하고 같은 이메일로 불러오면 3칸·2026-12-08 | 2.1 `Load` 이메일 A 저장·불러오기 |
| 저장된 값이 없으면 예외 없이 0칸·날짜 없음 | 2.2 `Load` 값 없음 |
| 숫자가 아닌 칸 수, `yyyy-MM-dd`가 아닌 날짜면 예외 없이 0칸·날짜 없음 | 2.3 `Load` "abc", "not-a-date"·"2026/12/08" |
| 칸 수가 8 또는 -1이면 0칸·날짜 없음 | 2.2 `Load` "8", "-1" |
| 칸 수 3인데 날짜가 비어 있으면 0칸·날짜 없음 | 2.2 `Load` 칸 수 3·날짜 없음 |
| 이메일 A로 저장하고 이메일 B로 불러오면 0칸·날짜 없음 | 2.1 `Load` 이메일 B |
| 이메일이 비어 있으면 저장소 생성 시 예외 | 2.3 생성자 null·빈 문자열·공백 |
| `ar-SA` 문화권에서 저장하고 불러와도 같은 날짜 | 2.1 `ar-SA` 2줄 |
| 각 테스트는 테스트 전용 이메일 키를 쓰고 끝나면 지운다 | 2.절 머리말(모든 시나리오에 적용) |
| 완료 조건 밖에서 더한 시나리오 | 2.1 `Save` 키·값 확인 3줄과 덮어쓰기, 2.2 칸 수 0·1·7, 날짜만 있는 경우, 칸 수 0에 날짜, 이메일 접두사 구분, 2.3 소수 칸 수, 없는 날짜 |

## 4. Play로 확인

- [ ] Given 로그인해서 1일차를 받았을 때, When Play를 멈췄다 같은 계정으로 다시 들어와 창을 열면, Then 1일차는 받음이고 오늘은 받을 수 없다.
- [ ] Given 계정 A로 1일차를 받았을 때, When 처음 쓰는 계정 B로 들어와 창을 열면, Then 1일차가 오늘 받을 칸이고 받을 수 있다.
- [ ] Given 로그인하지 않은 채 GameScene을 Play로 열었을 때, When 매니저가 시작되면, Then 경고 로그를 남기고 `LoginScene`을 연다.
