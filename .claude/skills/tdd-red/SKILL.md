---
name: tdd-red
description: test-scenarios로 승인된 docs/features/{기능}/issue-{N}.md의 시그니처와 테스트 시나리오를 읽어, 시그니처대로 NotImplementedException만 던지는 빈 껍데기(stub)와 실패하는 NUnit EditMode 테스트를 만든다. "/tdd-red fever 1", "/tdd-red 1", "이슈 1 실패하는 테스트 써 줘", "시나리오를 테스트로 바꿔 줘"처럼 TDD의 Red 단계를 할 때 쓴다. 구현은 하지 않는다.
argument-hint: "[기능] 이슈번호 (예: fever 1, attendance 2, 1)"
---

# tdd-red

승인된 테스트 시나리오를 실패하는 테스트 코드로 바꾼다. 테스트가 컴파일되도록 시그니처대로 빈 껍데기(stub)를 만들고, 새 테스트가 모두 "구현이 없어서" 실패하는 것을 확인한다.

입력: `$ARGUMENTS` (기능 이름을 먼저 쓰고 이슈 번호를 쓴다. 예: `fever 1`, `attendance 2`. 기능 이름은 `Docs/features/`의 폴더 이름이다. 기능 이름 없이 번호만 줄 수도 있다. 예: `1`)

## 원칙

- **테스트 파일과 stub만 만든다.** stub에 구현을 넣지 않는다. 테스트를 통과시키려고 stub을 고치지 않는다.
- 씬, 프리팹, 에셋(`Assets/07_Data` 포함)은 만들지 않는다. `.cs`와 Unity가 만드는 그 `.meta`만 생긴다.
- `issue-{N}.md`에 적힌 시그니처와 시나리오만 쓴다. 시그니처를 바꾸거나 시나리오를 더하고 빼야 할 것 같으면 **멈추고** 알린다. 고치는 일은 `test-scenarios` 단계로 돌아가서 한다.
- 기존 테스트와 기존 코드는 고치지 않는다. 기존 테스트가 실패하면 고치지 말고 어떤 테스트가 왜 실패했는지 알린다(`CLAUDE.md` 단위 테스트 규칙).
- 코드는 `CLAUDE.md`의 코드 규칙과 `.editorconfig`를 따른다. 아웃게임·UI면 `.claude/rules/outgame.md`, 인게임이면 `.claude/rules/ingame.md`도 읽는다.
- 커밋과 push는 사람이 요청할 때만 한다.
- 대화 말투는 사용자 지침을 따른다. 코드 주석은 한국어로 쓴다.

## 문서 자리

- 기능 문서는 `Docs/features/{기능}/`에 있다(`git ls-files Docs`로 대소문자를 확인한다).
- `{기능}`은 `$ARGUMENTS`에 있으면 그것을 쓴다. 그 이름의 폴더가 `Docs/features/` 아래에 없으면 **멈추고** 있는 폴더 목록을 알린다.
- 기능 이름이 없으면 `Docs/features/` 아래 `issues.md`가 있는 폴더가 하나뿐일 때만 그것을 쓴다. 둘 이상이면 **멈추고** 어느 기능인지 묻는다(`fever 1`처럼 기능 이름을 먼저 쓰라고 알린다).
- 아래 경우에는 **멈추고** 알린다. 먼저 `/test-scenarios {기능} {N}`을 돌려야 한다.
  - `issue-{N}.md`가 없다.
  - 시그니처(1장)나 테스트 시나리오(2장)가 비어 있다.

## 먼저 읽을 것

- `issue-{N}.md` 전체: 시그니처(파일, 멤버, 실패하는 경우, 정한 것), 시나리오, 테스트 준비 방법 메모
- 기존 테스트 하나 이상: `Assets/01_Script/Tests/Editor/Upgrade/UpgradeTests.cs`(이름, 주석, `CreateSpec`/`SetField` 리플렉션 도우미의 모양)
- 시그니처가 기대는 기존 타입(예: `Currency`, `CurrencyType`)

## 단계

### 1단계. 시그니처와 시나리오 읽기

- `issue-{N}.md`의 1장에서 만들 파일과 멤버를, 2장에서 시나리오 목록을 읽는다.
- 시나리오가 다루는 대상 타입별로 묶는다. 테스트 파일 하나가 대상 타입 하나다.
- 테스트 파일 자리: `issue-{N}.md`에 적혀 있으면 그대로 쓴다. 없으면 `Assets/01_Script/Tests/Editor/{기능 폴더}/{대상 타입}Tests.cs`로 한다(예: `Tests/Editor/Attendance/AttendanceRewardTableSOTests.cs`). `{기능 폴더}`는 `spec-fixed.md` 파일 배치 장의 테스트 자리를 따른다.

### 2단계. 빈 껍데기(stub) 만들기

시그니처 1.1장의 `.cs` 파일을 모두 그 자리에 만든다. 목적은 테스트가 컴파일되는 것이다.

- 타입 선언, 상속·구현, 특성(`[Serializable]`, `[CreateAssetMenu]`), `[SerializeField] private` 필드, `const` 값은 시그니처 그대로 둔다. 선언이지 구현이 아니다.
- 메서드, 생성자, 프로퍼티 getter의 본문에는 `throw new NotImplementedException();`만 둔다.
  - 메서드: `public void Validate() { throw new NotImplementedException(); }` (중괄호는 새 줄에서 연다)
  - 프로퍼티: `public IReadOnlyList<AttendanceReward> Rewards => throw new NotImplementedException();`
  - 시그니처 주석에 `// => _rewards`처럼 구현 힌트가 있어도 stub에서는 쓰지 않는다. 힌트는 주석으로 남긴다.
- Unity 메서드(`Awake`, `Start`, `OnDestroy` 등)와 `private` 메서드도 같은 규칙이다. 씬과 프리팹에 붙이지 않으므로 Play에 영향이 없다.
- 클래스 위에 무엇을 하는 클래스인지 한국어 주석 한 줄, 멤버마다 시그니처의 설명 주석을 단다.
- 이미 같은 파일이 있으면 덮어쓰지 않는다. 시그니처와 다른 곳만 알리고 **멈춘다**.
- 에셋(`*.asset`)은 만들지 않는다. 시그니처 표에 있어도 Green 단계나 사람이 Unity Editor에서 만든다.

### 3단계. 시나리오를 NUnit 테스트로 바꾸기

시나리오 하나가 `[Test]` 메서드 하나다.

- **자리**: 1단계에서 정한 테스트 파일
- **클래스**: `public class {대상 타입}Tests`, 위에 한국어 주석 한 줄(무엇을 확인하는 테스트인지)
- **이름**: 시나리오의 「조건이면 기대 동작이다」 부분을 밑줄로 이은 한국어 메서드 이름. 기존 테스트(`레벨_0이면_비용은_기본_비용이다`)처럼 쓴다.
  - 대상 이름과 `[정상]`·`[경계]`·`[예외]` 표시는 이름에 넣지 않는다(클래스 이름이 대상을 말한다).
  - 식별자에 쓸 수 없는 글자(`.`, `-`, `·`, 괄호, 쉼표, 백틱)는 빼거나 말로 바꾼다. 예: `-1` → `음수_1`, `double.NaN` → `NaN`
  - 같은 이름이 둘 생기면 조건을 더 구체적으로 써서 나눈다.
- **본문**: 준비 / 실행 / 확인 주석을 단다. 실행과 확인이 한 줄이면 `// 실행·확인:`으로 묶는다(기존 테스트와 같다).
  - 예외를 기대하는 시나리오: `Assert.Throws<기대 예외>(() => ...)`. 메시지 조건이 있으면 돌려받은 예외의 `Message`를 확인한다.
  - "예외 없이 끝난다" 시나리오: `Assert.DoesNotThrow(() => ...)`
  - 값 시나리오: `Assert.That(실제, Is.EqualTo(기대))`. 실수 계산이 있으면 `.Within(1e-9)`
- **준비 도우미**: `issue-{N}.md`의 준비 방법 메모를 따른다. `[SerializeField] private` 필드는 `UpgradeTests.SetField`처럼 리플렉션으로 채우고, ScriptableObject는 `ScriptableObject.CreateInstance<T>()`로 만들어 `[TearDown]`에서 `Object.DestroyImmediate`로 지운다.
- 시나리오에 적힌 값을 그대로 쓴다. 여러 테스트가 같은 값을 쓰면 `private const`로 뺀다.
- PlayerPrefs를 건드리는 테스트는 테스트 전용 키를 쓰고 `[TearDown]`에서 지운다.
- 테스트는 stub이 아니라 **시그니처가 약속한 동작**을 확인한다. stub이 던지는 `NotImplementedException`을 기대하는 테스트를 쓰지 않는다.

### 4단계. 컴파일과 EditMode 테스트 실행

1. 컴파일한다: `unity recompile`. 컴파일 오류가 있으면 테스트나 stub의 **선언**을 고친다(구현은 넣지 않는다).
2. 코드 스타일을 확인한다: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`. 새 파일에서 걸린 것만 고친다.
3. EditMode 테스트를 모두 돌린다: `unity command test run --mode editor --result-only --timeout 300`.
   - 에디터가 리로드 중이라 닿지 못하면 잠시 뒤 다시 돌린다(`.claude/hooks/domain-tests.sh`와 같다).
   - 실패하면 결과가 목록 대신 `Tests Failed: N of M tests failed: 이름…`으로 나온다. 테스트별 실패 이유가 보이지 않으면 Unity Test Runner 창이나 Console에서 확인한다.
4. 결과를 테스트마다 판단한다.

| 결과 | 판단 | 할 일 |
| --- | --- | --- |
| 새 테스트가 `NotImplementedException`으로 실패 | 맞다 | 그대로 둔다 |
| 새 테스트가 `Expected: <기대 예외> But was: <NotImplementedException>`으로 실패 | 맞다 (예외 시나리오) | 그대로 둔다 |
| 새 테스트가 컴파일 오류, `NullReferenceException`, 준비 코드의 리플렉션 실패(필드 이름 틀림) 등 다른 이유로 실패 | 틀리다 | 테스트를 고친다. 시나리오의 기대 동작은 바꾸지 않는다 |
| 새 테스트가 처음부터 통과 | 알릴 것 | 지우거나 억지로 실패시키지 않는다. 왜 통과하는지 적는다(예: 기존 타입의 규칙만 확인하는 테스트, `const`만 읽는 테스트) |
| 기존 테스트가 실패 | 알릴 것 | 고치지 않는다. 어떤 테스트가 왜 실패했는지 적는다 |

- 테스트를 고친 뒤에는 3번부터 다시 돌린다.

### Stop 훅에 대해

`4.Domain` 아래 파일이 커밋되지 않은 채 있으면, Claude가 멈출 때 `.claude/hooks/domain-tests.sh`가 EditMode 테스트를 돌리고 실패를 알린다. Red 단계에서는 새 테스트가 실패하는 것이 목표이므로, 훅이 알린 실패가 4단계에서 확인한 "구현이 없어서" 실패와 같으면 구현을 넣거나 테스트를 고치지 말고 그대로 보고하고 끝낸다. 훅이 알린 실패 가운데 기존 테스트가 있으면 그것을 보고한다.

### 5단계. 결과 보고

첫 줄에 이렇게 적는다.

```
새 테스트 N개 중 N개 실패, 기존 테스트 N개 통과
```

이어서 적는다.

- 만든 파일: stub 파일과 테스트 파일 경로
- 시나리오와 테스트 메서드의 대응(정상 / 경계 / 예외별 개수). 시나리오 수와 테스트 수가 같아야 한다
- 처음부터 통과한 테스트와 그 이유
- 실패 이유가 "구현이 없어서"가 아니었다가 고친 테스트와 무엇을 고쳤는지
- 기존 테스트 실패가 있으면 그 이름과 이유
- 다음 단계: stub에 구현을 넣어 새 테스트를 통과시킨다(Green). 에셋과 씬·프리팹 연결도 그때 한다
- 커밋하지 않았다면 "커밋하지 않았다"고 적는다
