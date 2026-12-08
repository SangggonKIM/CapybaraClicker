---
name: tdd-auto-loop
description: 기능 이름과 이슈 번호(또는 2-5 같은 범위)를 받아 CLAUDE.md 「TDD 이슈 사이클」을 시나리오 → Red → Green → 화면 연결 → 완료 조건 검증 → Play 확인 → Refactor → 커밋 순서로 사람에게 묻지 않고 끝까지 돌린다. 단계마다 서브에이전트를 따로 띄우고 결과는 정해진 JSON으로만 받는다. 화면 연결과 Play 확인은 unity-editor-mcp로 서브에이전트가 직접 하고, 기계로 판정할 수 없는 것(보기 좋은지 같은 시각 판단)만 끝날 때 사람이 볼 목록으로 남긴다. "/tdd-auto-loop fever 1", "/tdd-auto-loop attendance 2-5", "/tdd-auto-loop 2", "피버 이슈 3 자동으로 끝까지 돌려 줘"처럼 TDD 사이클을 자율로 돌릴 때 쓴다.
argument-hint: "[기능] 이슈번호 또는 범위 (예: fever 1, attendance 2-5, 2)"
---

# tdd-auto-loop

이슈 하나를 `CLAUDE.md` 「TDD 이슈 사이클」 순서로 사람의 동의 없이 끝까지 돌린다. 사이클의 4단계(화면 연결과 Play 확인)는 unity-editor-mcp로 서브에이전트가 대신한다(4단계 화면 연결, 6단계 Play 확인). 「Play로 확인」 완료 조건 가운데 기계로 판정할 수 없는 시각 판단만 끝날 때 사람이 볼 목록으로 남긴다.

입력: `$ARGUMENTS` (기능 이름을 먼저 쓰고 이슈 번호나 범위를 쓴다. 기능 이름은 `Docs/features/`의 폴더 이름이다)

- 이슈 번호 하나: `fever 1`, `attendance 2`
- 범위: `fever 1-3` → 1, 2, 3을 한 이슈씩 차례로 돌린다. 한 이슈가 STOP이면 거기서 멈추고 뒤 이슈는 돌리지 않는다.
- 기능 이름 없이 번호만 줄 수도 있다: `2`, `2-5`. 이때는 `Docs/features/` 아래 `issues.md`가 있는 폴더가 하나뿐일 때만 그 폴더를 쓴다. 둘 이상이면 0단계에서 STOP이다.

## 원칙

- **사람에게 묻지 않는다.** 모호하면 추측하지 않고 STOP한다. STOP도 묻지 않고 기록만 하고 끝낸다.
- **이 세션은 코드 본문을 직접 보지 않는다.** `Assets/` 아래 `.cs`를 Read·Grep·`cat`·`git diff`(본문)로 열지 않는다. 코드는 서브에이전트만 본다. 이 세션이 보는 것은 서브에이전트의 결과 JSON, `git status --porcelain`, `git diff --name-only`, `git hash-object`처럼 파일 이름과 해시뿐이다. 문서(`issues.md`, `issue-{N}.md`)는 읽고 쓸 수 있다.
- **단계마다 서브에이전트를 따로 띄운다.** Agent(Task) 도구로 띄우고, 다음 단계가 결과에 기대므로 `run_in_background: false`로 기다린다. 앞 단계의 서브에이전트를 이어 쓰지 않는다(SendMessage 금지). 단계 사이에 넘기는 것은 결과 JSON과 문서뿐이다.
- **완료 조건 검증은 `ac-verifier` 에이전트로 한다.** Green을 한 서브에이전트와 반드시 다른 에이전트다.
- **기능 이름은 0단계에서 한 번 정하고, 하위 Skill과 에이전트를 부를 때마다 반드시 넘긴다.** 입력에 기능 이름이 없었어도 0단계가 정한 이름을 `{기능}`으로 넘긴다(`/tdd-red fever 1`처럼 번호만 넘기지 않는다). 하위에서 폴더를 다시 추측하게 두지 않는다.
- 하위 Skill(`test-scenarios`, `tdd-red`, `tdd-green`, `tdd-refactor`)의 규칙은 그대로 지킨다. 바뀌는 것은 「멈추고 승인을 기다린다」뿐이고, 그것은 아래 「자율 모드」로 스스로 통과한다.
- **씬·프리팹은 화면 연결 서브에이전트만 고친다.** Unity Editor가 켜져 있어야 하고, unity-editor-mcp 도구를 쓴다(ToolSearch로 `unity-editor-mcp`를 불러온다). 파일을 손으로 고치지 않고 `.meta`와 GUID를 지킨다. Editor에 닿지 않으면 추측하지 않고 STOP한다.
- Play 모드에 들어갔으면 어떤 결과든 반드시 Play 모드를 끝내고 씬을 저장 상태로 되돌린 뒤 단계를 마친다.
- `git push`는 하지 않는다. 커밋까지만 한다.
- 대화 말투는 사용자 지침을 따른다. 문서는 한국어 "~한다" 문체로 쓴다.

## 자율 모드 (모든 서브에이전트 요청 끝에 그대로 붙인다)

```
[자율 모드]
- 하위 Skill에 「멈추고 승인을 기다린다」, 「사람이 고른다」는 곳이 있으면 사람 대신 스스로 승인하고 다음으로 간다.
- 사람에게 묻지 마라. 모호하면 STOP한다. 추측하지 마라.
  - 문서(issues.md, prd.md, spec-fixed.md, 앞 이슈의 issue-*.md)나 기존 코드 패턴으로 정해지는 것은 정하고 근거를 적는다.
  - 근거 없이 골라야 하는 것이 하나라도 있으면 그 단계는 STOP이다.
- 출력은 아래에 정한 JSON 한 블록(```json … ```)만 쓴다. 그 앞뒤에 다른 글을 쓰지 않는다.
- JSON의 키 이름, 키 순서, 값의 타입을 바꾸지 않는다. 없는 값은 빈 배열 [] 또는 null로 둔다.
- 커밋과 push는 하지 않는다. (커밋 단계 제외)
```

## 진행 표시

단계가 끝날 때마다 한 줄만 쓴다. 이슈가 여럿이면 앞에 이슈 번호를 붙인다.

```
[이슈 2][사전 점검] OK
[이슈 2][시나리오] OK (정상 4, 경계 3, 예외 2)
[이슈 2][Red] OK (새 테스트 9개 실패, 이미 동작 0)
[이슈 2][Green] 다시 (1번째 실패: 2개 남음)
[이슈 2][Green] OK (2번째)
[이슈 2][화면 연결] OK (연결 3, 확인 3)
[이슈 2][검증] OK (EditMode 3/3 충족)
[이슈 2][Play] OK (pass 2, 사람이 볼 것 1)
[이슈 2][Play] STOP(Play 확인 실패: …)
[이슈 2][Refactor] OK (고침 2, 건너뜀 0)
[이슈 2][커밋] OK a1b2c3d
[이슈 3][Red] STOP(그 밖의 실패 1개)
[이슈 4][Green] STOP(3번 실패)
[이슈 5][Red·Green] 건너뜀 (EditMode 완료 조건 없음)
```

## 결과 JSON 받기 (모든 단계 공통)

1. 서브에이전트 출력에서 ```json 블록 하나를 찾아 읽는다.
2. 모양을 검사한다: 그 단계에 정한 키가 모두 있고, 타입이 맞고(숫자는 숫자, 배열은 배열), `stage`·`issue`가 맞고, `status`가 정한 값 가운데 하나다.
3. 모양이 틀리면(블록이 없음, 둘 이상, 키 빠짐, 타입 틀림)
   - Green이 아닌 단계: 같은 요청으로 서브에이전트를 **새로** 1번 더 띄운다. 또 틀리면 STOP(「JSON 모양 2번 틀림」).
   - Green: 모양이 틀린 것도 Green 시도 1번으로 센다.
4. 모양이 맞으면 `status`와 그 단계의 STOP 조건으로 판단한다. 서브에이전트가 `OK`라고 해도 이 세션이 정한 STOP 조건에 걸리면 STOP이다.

## 0단계. 사전 점검 (이 세션이 직접 한다)

서브에이전트를 띄우지 않는다. 코드를 보지 않고 확인할 수 있다.

1. 기능 폴더를 정한다(`git ls-files Docs`로 대소문자 확인, `Docs/features/{기능}/`). 입력에 기능 이름이 있으면 그 폴더를 쓰고, 없으면 `issues.md`가 있는 폴더가 하나뿐일 때만 그것을 쓴다. 정해진 폴더 이름이 이후 모든 단계의 `{기능}`이다.
2. `issues.md`에 `## 이슈 {N}.` 제목이 있고, 그 아래 `### 완료 조건`에 「EditMode 테스트로 확인」과 「Play로 확인」 줄이 있다.
3. 「EditMode 테스트로 확인」 아래에 Given-When-Then 조건이 하나라도 있는지 센다. 없거나 "새 EditMode 테스트는 없다"고 적혀 있으면 이 이슈는 **EditMode 없음**으로 표시한다(Red·Green을 건너뛴다).
4. `git status --porcelain`이 비어 있다.

STOP 조건

| 조건 | 이유 문구 |
| --- | --- |
| 기능 폴더가 둘 이상이고 `$ARGUMENTS`에 기능 이름이 없다 | 기능 폴더를 정할 수 없음(기능 이름을 먼저 쓴다: `fever 1`) |
| `$ARGUMENTS`의 기능 이름이 `Docs/features/` 아래 폴더에 없다 | 기능 폴더 {기능} 없음 |
| `issues.md`에 이슈 {N}이 없다 | issues.md에 이슈 {N} 없음 |
| 이슈 {N}에 완료 조건 장이 없거나 비었다 | 완료 조건 없음 |
| 커밋하지 않은 변경이 있다 | 커밋하지 않은 변경 있음: {파일 목록} |

0단계 STOP은 `issue-{N}.md`가 없을 수 있으니 기록할 수 있으면 기록하고, 없으면 최종 보고에만 적는다.

통과하면 기준 커밋을 적어 둔다: `git rev-parse HEAD` → `base`.

## 1단계. 시나리오 (서브에이전트)

요청

```
/test-scenarios {기능} {N} 을 따라 Docs/features/{기능}/issue-{N}.md의 시그니처와 테스트 시나리오를 만든다.
- issue-{N}.md가 이미 있으면 덮어쓰지 않고 빈 장만 채운다. 이미 채워진 장은 그대로 두고 센다.
- 지금 코드만으로 이미 통과할 시나리오(기존 타입의 규칙만 확인, const만 읽음 등)는 줄 끝에 「(이미 동작)」을 붙이고 already_working에 넣는다. 확실하지 않으면 붙이지 않는다.
- 결과 JSON:
{자율 모드}
```

결과 JSON

```json
{
  "stage": "scenarios",
  "issue": 2,
  "status": "OK",
  "doc": "Docs/features/attendance/issue-2.md",
  "scenario_count": { "normal": 4, "boundary": 3, "exception": 2 },
  "already_working": ["`AttendanceRecord.MaxDay` — 상수 7을 읽으면 7이다"],
  "editmode_criteria": [
    { "criterion": "Given 오늘 아직 받지 않았을 때, When 받으면, Then …", "scenarios": ["2.1 `AttendanceRecord.TryClaim` 첫날"] }
  ],
  "play_criteria": ["Given 출석 창이 열려 있을 때, When ClaimButton을 누르면, Then …"],
  "decided": [{ "item": "받을 수 없을 때 반환", "choice": "false 반환", "basis": "Upgrade.TryLevelUp 패턴" }],
  "stop_reason": null
}
```

- `status`: `"OK"` 또는 `"STOP"`

STOP 조건

| 조건 | 이유 문구 |
| --- | --- |
| 서브에이전트가 `STOP`을 돌려줬다 | 그 `stop_reason` |
| EditMode 있음 이슈인데 시나리오 합계가 5개보다 적다 | 시나리오 {n}개(5개 미만) |
| `editmode_criteria` 가운데 `scenarios`가 빈 것이 있다 | 시나리오가 없는 완료 조건: {조건} |
| `decided`에 `basis`가 비었거나 null인 것이 있다 | 근거 없이 정한 것: {item} |

EditMode 없음 이슈는 시나리오 수 검사를 하지 않는다. 시그니처와 「Play로 확인」만 채워져도 된다.

## 2단계. Red (서브에이전트)

EditMode 없음 이슈는 건너뛰고 「Play로 확인」 목록에 이 이슈의 Play 조건을 모두 남긴다. 3단계도 건너뛴다.

요청

```
/tdd-red {기능} {N} 을 따라 stub과 실패하는 EditMode 테스트를 만든다.
- 새 테스트마다 실패 이유를 셋으로 나눈다.
  - not_implemented: NotImplementedException으로 실패(예외 시나리오의 "Expected <X> But was <NotImplementedException>" 포함)
  - not_doing_yet: 이미 있는 코드가 실행되었지만 아직 그 일을 하지 않아 Assert가 실패(기대 값과 다른 값). 왜 그런지 한 줄 적는다
  - other: 컴파일 오류, 테스트 준비 코드의 예외(NullReferenceException, 리플렉션 실패 등), 시나리오와 다른 잘못된 Assert
- other를 고쳐서 없앴다면 그 테스트는 고친 뒤의 이유로 센다. 고칠 수 없으면 other로 남긴다.
- 처음부터 통과한 테스트는 passed_from_start에 시나리오 문장과 함께 넣는다.
- 결과 JSON:
{자율 모드}
```

결과 JSON

```json
{
  "stage": "red",
  "issue": 2,
  "status": "OK",
  "new_tests": 9,
  "failed": { "not_implemented": 7, "not_doing_yet": 1, "other": 0 },
  "not_doing_yet": [{ "test": "AttendanceRecordTests.빈_기록이면_다음_칸은_1일차다", "why": "기존 생성자가 NextDay를 0으로 둔다" }],
  "other": [],
  "passed_from_start": [{ "test": "AttendanceRecordTests.최대_칸은_7이다", "scenario": "`AttendanceRecord.MaxDay` — 상수 7을 읽으면 7이다" }],
  "existing_tests": { "passed": 42, "failed": 0 },
  "files": ["Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs", "Assets/01_Script/Tests/Editor/Attendance/AttendanceRecordTests.cs"],
  "stop_reason": null
}
```

- `status`: `"OK"` 또는 `"STOP"`
- `files`: 만들거나 바꾼 파일. `.meta`는 적지 않는다(이 세션이 커밋 때 붙인다).

이 세션이 할 일

- `passed_from_start`의 `scenario`를 1단계의 `already_working`과 맞춘다.
- Red가 끝나면 `files` 가운데 `Assets/01_Script/Tests/` 아래 파일마다 `git hash-object {파일}`을 적어 둔다(Green·Refactor에서 테스트가 바뀌지 않았는지 볼 때 쓴다).

STOP 조건

| 조건 | 이유 문구 |
| --- | --- |
| 서브에이전트가 `STOP`을 돌려줬다 | 그 `stop_reason` |
| `failed.other`가 1 이상 | 그 밖의 실패 {n}개: {테스트 이름} |
| `passed_from_start`에 1단계 `already_working`에 없는 것이 있다 | 표시하지 않은 테스트가 처음부터 통과: {테스트 이름} |
| `existing_tests.failed`가 1 이상 | 기존 테스트 실패 {n}개 |
| `new_tests`가 1단계 시나리오 합계와 다르다 | 시나리오 {a}개, 테스트 {b}개 |

## 3단계. Green (서브에이전트, 최대 3번)

요청

```
/tdd-green {기능} {N} 을 따라 stub을 구현해 EditMode 테스트를 모두 통과시킨다.
- 테스트 파일(Assets/01_Script/Tests/ 아래)은 한 글자도 고치지 않는다. 고쳐야만 통과한다고 보이면 고치지 말고 test_change_needed에 적고 STOP한다.
- 씬·프리팹은 고치지 않는다. 사람이 Unity Editor에서 할 일은 editor_tasks에 적는다.
- {2번째부터} 앞 시도에서 실패한 테스트: {앞 결과의 failed_tests}. 그 실패 이유부터 본다.
- 결과 JSON:
{자율 모드}
```

결과 JSON

```json
{
  "stage": "green",
  "issue": 2,
  "attempt": 1,
  "status": "OK",
  "compile": "pass",
  "lint": "pass",
  "new_tests": { "passed": 9, "failed": 0 },
  "existing_tests": { "passed": 42, "failed": 0 },
  "failed_tests": [],
  "test_change_needed": [],
  "files": ["Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs"],
  "editor_tasks": ["UI_AttendancePopup.ClaimButton ← 자식 ClaimButton"],
  "stop_reason": null
}
```

- `status`: `"OK"`, `"FAIL"`(테스트가 아직 실패), `"STOP"`
- `compile`, `lint`: `"pass"` 또는 `"fail"`
- `failed_tests`: `[{ "test": "…", "message": "실패 메시지 한 줄" }]`

다시 하기

- `FAIL`이거나 JSON 모양이 틀리면 새 서브에이전트로 다시 한다. 앞 시도의 `failed_tests`를 요청에 넣는다.
- 3번째 시도까지 `OK`가 아니면 STOP(「3번 실패」).
- 시도마다 Red에서 적어 둔 테스트 파일 해시를 다시 잰다.

STOP 조건 (다시 하지 않고 바로 STOP)

| 조건 | 이유 문구 |
| --- | --- |
| 서브에이전트가 `STOP`을 돌려줬다 | 그 `stop_reason` |
| `test_change_needed`가 비어 있지 않다 | 테스트를 고쳐야 통과: {내용} |
| 테스트 파일 해시가 Red 때와 다르다 | 테스트 파일이 바뀜: {파일} |
| `existing_tests.failed`가 1 이상인 채로 3번째 시도가 끝났다 | 기존 테스트 실패 {n}개 |
| 3번 모두 `OK`가 아니다 | 3번 실패 |

## 4단계. 화면 연결 (서브에이전트, unity-editor-mcp)

Green의 `editor_tasks`와 이슈의 「Play로 확인」 조건에 필요한 씬·프리팹 연결을 Unity Editor에서 한다. `editor_tasks`가 비었고 Play 조건도 없으면 건너뛴다(`건너뜀`).

요청

```
{기능} {N} 이슈의 화면 연결을 한다. unity-editor-mcp 도구를 ToolSearch로 불러와 쓴다.
- 할 일: Green의 editor_tasks {목록}. 이슈의 「Play로 확인」 조건이 돌아가는 데 필요한 연결(SerializeField 연결, 컴포넌트 추가, 씬 배치)도 한다.
- CLAUDE.md의 「씬 Hierarchy」와 「UI」 규칙을 지킨다: 맞는 묶음 아래에 두고, 제공된 프리팹과 자식 이름을 그대로 쓰고, 코드로 UI를 새로 만들지 않는다. 프리팹은 프리팹 에셋에서, 씬은 GameScene에서 고친다.
- 04_Animation의 클립과 Animator Controller는 고치지 않는다.
- 연결할 대상이 둘 이상이거나 없어서 골라야 하면 STOP한다.
- 끝나면 씬·프리팹을 저장하고, 연결이 실제로 걸렸는지 get/find로 다시 읽어 확인한다. Unity Console에 컴파일 오류나 NullReference가 없는지도 본다.
- 결과 JSON:
{자율 모드}
```

결과 JSON

```json
{
  "stage": "wire",
  "issue": 2,
  "status": "OK",
  "done": [{ "task": "UI_AttendancePopup.ClaimButton ← 자식 ClaimButton", "target": "Assets/02_Prefab/UI/UI_AttendancePopup.prefab", "verified": true }],
  "not_done": [],
  "console_errors": [],
  "files": ["Assets/02_Prefab/UI/UI_AttendancePopup.prefab"],
  "stop_reason": null
}
```

- `status`: `"OK"` 또는 `"STOP"`
- `files`: 바뀐 씬·프리팹·에셋. `.meta`는 적지 않는다.

STOP 조건

| 조건 | 이유 문구 |
| --- | --- |
| 서브에이전트가 `STOP`을 돌려줬다(Editor에 닿지 않음 포함) | 그 `stop_reason` |
| `not_done`이 비어 있지 않다 | 연결하지 못함: {task} |
| `done`에 `verified`가 false인 것이 있다 | 연결 확인 실패: {task} |
| `console_errors`가 비어 있지 않다 | Console 오류 {n}개 |

## 5단계. 완료 조건 검증 (`ac-verifier` 에이전트)

`subagent_type: "ac-verifier"`로 띄운다. Green을 한 서브에이전트에게 맡기지 않는다. 화면 연결 뒤에 하므로 「Play로 확인」의 연결 여부도 이때 판정된다.

요청

```
{기능} {N} 이슈의 완료 조건을 검증한다. 에이전트 정의의 검증 방법과 판정 기준을 따르되, 출력 형식은 아래 JSON으로 바꾼다.
- 판정 값: ✅ → "met", ⚠️ → "partial", ❌ → "unmet"
- 「Play로 확인」 조건도 연결 여부를 판정하고, Play에서 실제로 볼 것을 what_to_see에 한 줄로 적는다. 실제로 돌려 보는 일은 다음 단계가 한다.
- 결과 JSON:
{자율 모드}
```

결과 JSON

```json
{
  "stage": "verify",
  "issue": 2,
  "status": "OK",
  "editmode": [
    { "criterion": "Given …, When …, Then …", "verdict": "met", "test": "AttendanceRecordTests.오늘_받지_않았으면_받을_수_있다", "evidence": "AttendanceRecord.cs:31 — 마지막으로 받은 날과 오늘을 비교한다" }
  ],
  "play": [
    { "criterion": "Given …, When …, Then …", "verdict": "partial", "what_to_see": "창을 열고 ClaimButton을 누르면 1일차 칸에 받음 표시가 뜬다", "missing": "ClaimButton 연결이 {fileID: 0}" }
  ],
  "boundaries": [{ "boundary": "7일차 다음은 1일차", "status": "present" }],
  "suggested_scenarios": [],
  "stop_reason": null
}
```

- `status`: `"OK"` 또는 `"STOP"`
- `boundaries[].status`: `"present"`, `"missing"`, `"out_of_scope"`

STOP 조건

| 조건 | 이유 문구 |
| --- | --- |
| `editmode`에 `"partial"`이나 `"unmet"`이 있다 | 완료 조건 미충족: {조건} |
| `boundaries`에 `"missing"`이 있다 | 빠진 경계: {경계} |
| `suggested_scenarios`가 비어 있지 않다 | 더할 시나리오 {n}개 |

- STOP일 때 `suggested_scenarios`를 「자율 루프 STOP」 절에 그대로 옮긴다. 사람이 2단계(Red)로 돌아가 테스트를 더할 수 있게 하기 위해서다.
- `play`의 판정은 여기서 STOP 조건이 아니다. 모두 6단계 Play 확인의 입력으로 넘긴다.
- EditMode 없음 이슈는 `editmode`가 빈 배열이어도 된다.

## 6단계. Play 확인 (서브에이전트, unity-editor-mcp)

5단계 `play` 목록의 조건을 Play 모드에서 직접 돌려 본다. `play`가 비었으면 건너뛴다(`건너뜀`). 5단계가 낸 `what_to_see`를 그대로 넘긴다.

요청

```
{기능} {N} 이슈의 「Play로 확인」 조건을 Play 모드에서 확인한다. unity-editor-mcp 도구를 ToolSearch로 불러와 쓴다.
- 확인할 조건: {5단계 play 목록(criterion, what_to_see)}
- 순서: GameScene을 열고 → 시작(start) → 조건마다 입력(simulate_pointer·simulate_key)이나 값 읽기(get·eval)로 Then을 확인 → game_view로 캡처 → 끝(stop).
- 입력은 신형 Input System 경로로 보낸다. 세로 화면 1080×2400 기준으로 확인한다.
- 값과 상태로 판정할 수 있는 것은 "pass"/"fail"로 판정한다. 보기 좋은지, 배치가 맞는지 같은 시각 판단은 판정하지 말고 "needs_human"으로 두고 캡처 경로를 evidence에 적는다.
- 어떤 경우에도 Play 모드를 끝내고 씬을 저장하지 않은 변경을 남기지 않는다. 캡처는 Assets 밖(Screenshots/)에 쓴다.
- Play 중 예외·오류 로그가 나오면 console_errors에 적는다.
- 결과 JSON:
{자율 모드}
```

결과 JSON

```json
{
  "stage": "play",
  "issue": 2,
  "status": "OK",
  "checks": [
    { "criterion": "Given …, When …, Then …", "verdict": "pass", "evidence": "ClaimButton 클릭 뒤 Day1 슬롯의 Claimed가 true" },
    { "criterion": "Given …, When …, Then …", "verdict": "needs_human", "evidence": "Screenshots/attendance-popup.png — 7칸 배치가 보기 좋은지" }
  ],
  "console_errors": [],
  "play_mode_exited": true,
  "files": [],
  "stop_reason": null
}
```

- `status`: `"OK"` 또는 `"STOP"`
- `verdict`: `"pass"`, `"fail"`, `"needs_human"`

STOP 조건

| 조건 | 이유 문구 |
| --- | --- |
| 서브에이전트가 `STOP`을 돌려줬다(Editor에 닿지 않음 포함) | 그 `stop_reason` |
| `checks`에 `"fail"`이 있다 | Play 확인 실패: {조건} |
| `console_errors`가 비어 있지 않다 | Play 중 오류 {n}개 |
| `play_mode_exited`가 false | Play 모드가 끝나지 않음 |
| `checks`가 5단계 `play`보다 적다 | Play 조건 {a}개 중 {b}개만 확인 |

- `fail`로 STOP하면 「자율 루프 STOP」 절에 실패한 조건과 증거를 적고, 사람이 고쳐야 할 곳이 EditMode로 확인 가능한 로직이면 2단계(Red)로 돌아가 테스트부터 더하라고 적는다.
- `needs_human`은 STOP이 아니다. 「사람이 볼 것」 목록에 캡처 경로와 함께 남긴다.

## 7단계. Refactor (서브에이전트)

요청

```
/tdd-refactor {기능} {N} 을 따라 이번 이슈 파일을 점검하고 고친다.
- 고칠 목록 승인은 스스로 한다. 「범위 밖」, 「연결이 끊김」, 「동작이 바뀜」, 「결정 다시 보기」로 나눈 것은 고치지 않고 left에 적기만 한다. 나머지는 모두 승인한 것으로 보고 하나씩 고친다.
- 테스트 파일은 고치지 않는다.
- 고칠 것이 없으면 fixed를 비우고 OK로 끝낸다.
- 결과 JSON:
{자율 모드}
```

결과 JSON

```json
{
  "stage": "refactor",
  "issue": 2,
  "status": "OK",
  "fixed": [{ "no": 1, "check": "중복", "file": "Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs:24", "summary": "같은 범위 검사 두 곳을 하나로 합쳤다" }],
  "skipped": [{ "no": 2, "reason": "두 방법 모두 테스트가 깨짐" }],
  "left": { "out_of_scope": [], "breaks_link": [], "changes_behavior": [], "revisit_decision": [] },
  "tests": { "before": 51, "after": 51, "failed": 0 },
  "lint": "pass",
  "files": ["Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs"],
  "stop_reason": null
}
```

- `status`: `"OK"` 또는 `"STOP"`

STOP 조건

| 조건 | 이유 문구 |
| --- | --- |
| 서브에이전트가 `STOP`을 돌려줬다 | 그 `stop_reason` |
| `tests.failed`가 1 이상이거나 `tests.after`가 `tests.before`와 다르다 | 리팩터 뒤 테스트가 깨짐 |
| `tests.before`가 Green의 통과 수(새+기존)와 다르다 | 리팩터 시작 전 테스트 수가 다름 |
| `lint`가 `"fail"` | 코드 스타일 검사 실패 |
| 테스트 파일 해시가 Red 때와 다르다 | 테스트 파일이 바뀜: {파일} |

## 8단계. 커밋 (서브에이전트)

이 세션이 먼저 커밋할 파일을 정한다.

1. `issue-{N}.md` + Red·Green·화면 연결·Play 확인·Refactor JSON의 `files`를 합친다. 씬·프리팹은 화면 연결 `files`에서 온다.
2. 새로 생긴 `.cs`·폴더마다 Unity가 만든 `.meta`를 붙인다(`git status --porcelain`에 보이는 것만).
3. `git status --porcelain`의 변경 가운데 이 목록에 없는 것이 있으면 STOP(「이번 이슈 밖의 변경: {파일}」). 0단계에서 트리가 깨끗했으므로 다른 변경은 생기면 안 된다.

요청

```
아래 파일만 git add하고 main에 커밋한다. 다른 파일은 add하지 않는다. git add -A, git add . 를 쓰지 않는다. push하지 않는다.
파일: {목록}
- 메시지 제목: 「feat: {기능 이름} 이슈 {N} {issues.md의 이슈 제목}」. 구현 파일 없이 문서만 바뀌었으면 「docs: {기능 이름} 이슈 {N} {이슈 제목} 시나리오」. {기능 이름}은 `Docs/features/{기능}/issues.md` 첫 제목에서 「 이슈 분해」를 뺀 말이다(예: 「출석체크」, 「피버 모드」).
- 본문: 한 줄 띄우고, 무엇을 만들었는지 한국어 문장 두세 개(기존 커밋과 같은 문체). 파일 내용은 git diff --cached로 본다.
- 훅(.husky/pre-commit, commit-msg)을 --no-verify로 건너뛰지 않는다. 훅이 막으면 고치지 말고 STOP한다.
- 결과 JSON:
{자율 모드}
```

결과 JSON

```json
{
  "stage": "commit",
  "issue": 2,
  "status": "OK",
  "hash": "a1b2c3d",
  "subject": "feat: 출석 이슈 2 오늘 보상 받기",
  "files": ["Docs/features/attendance/issue-2.md", "Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs"],
  "hook": "pass",
  "stop_reason": null
}
```

- `status`: `"OK"` 또는 `"STOP"`
- `hook`: `"pass"` 또는 `"fail"`

이 세션이 확인할 것: `git status --porcelain`이 비어 있고, `git log -1 --format=%s`가 `subject`와 같다. 아니면 STOP(「커밋 뒤 남은 변경」).

## STOP하면

1. 진행 표시 한 줄을 쓴다: `[이슈 {N}][{단계}] STOP({이유 문구})`
2. `Docs/features/{기능}/issue-{N}.md` 끝에 아래 절을 더한다. 이미 있으면 그 아래에 새 항목으로 잇는다.

```
## 자율 루프 STOP

### {YYYY-MM-DD} {단계}

- 이유: {이유 문구}
- 마지막 결과: {그 단계 JSON에서 이유를 보여 주는 값 몇 개}
- 지금 상태: {끝난 단계} 까지 끝남, 커밋하지 않음
- 다음에 사람이 할 일: {예: 시나리오 2.3에 더할 시나리오를 넣고 /tdd-red {기능} {N}부터 다시}
```

3. 커밋하지 않는다. 바뀐 파일은 그대로 둔다(되돌리지 않는다). 사람이 이어서 볼 수 있게 하기 위해서다.
4. 범위의 뒤 이슈는 돌리지 않는다.
5. 끝날 때 보고로 간다.

STOP 상태로 끝나면 커밋하지 않은 `4.Domain` 변경이 남아 Stop 훅(`.claude/hooks/domain-tests.sh`)이 테스트 실패를 알릴 수 있다. STOP 이유와 같은 실패면 그대로 두고, 훅 결과를 보고에 한 줄 덧붙인다. 고치려고 하지 않는다.

## 끝날 때 보고

이슈마다 아래를 쓴다.

```
### 이슈 {N}. {제목} — 끝남 / STOP({단계})

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | |
| 시나리오 | OK | 정상 4, 경계 3, 예외 2, 이미 동작 0 |
| Red | OK | 새 테스트 9개 실패(구현 없음 8, 아직 안 함 1) |
| Green | OK | 2번째 시도, 새 9/9 통과, 기존 42/42 |
| 화면 연결 | OK | 연결 3, 확인 3 |
| 검증 | OK | EditMode 3/3 met, Play 3개 |
| Play | OK | pass 2, 사람이 볼 것 1 |
| Refactor | OK | 고침 2, 건너뜀 0, 테스트 51/51 |
| 커밋 | OK | a1b2c3d feat: 출석 이슈 2 오늘 보상 받기 |

#### Play에서 자동으로 확인한 것
- {criterion} — pass, {evidence}

#### 「Play로 확인」 (사람이 볼 것: needs_human만)
- [ ] {완료 조건 원문}
  - 볼 것: {what_to_see}
  - 캡처: {evidence의 Screenshots 경로}

#### 화면 연결에서 한 일
- {done의 task와 target}

#### 리팩터에서 남긴 것
- {left의 항목, 없으면 없음}
```

- 건너뛴 단계는 결과를 `건너뜀`으로 쓴다(EditMode 없음 이슈의 Red·Green).
- STOP한 이슈는 그 뒤 단계를 `-`로 쓰고, 「자율 루프 STOP」 절에 적은 이유를 한 줄 붙인다.
- 사람이 볼 것(needs_human)이 하나라도 남았으면, 사람이 그것을 보기 전까지 그 이슈는 다 끝난 것이 아니라고 마지막에 한 줄 적는다. 없으면 적지 않는다.
- 커밋은 했지만 push하지 않았다고 적는다.
