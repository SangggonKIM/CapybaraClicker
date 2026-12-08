---
name: tdd-green
description: tdd-red로 만든 stub에 구현을 넣어, issue-{N}.md의 실패하는 EditMode 테스트를 모두 통과시킨다. 테스트는 고치지 않고, 시그니처와 spec-fixed.md의 규칙만큼만 구현한다. 씬·프리팹 연결과 「Play로 확인」은 사람이 Unity Editor에서 할 일로 정리해 넘긴다. "/tdd-green fever 1", "/tdd-green 1", "이슈 1 구현해 줘", "테스트 통과시켜 줘"처럼 TDD의 Green 단계를 할 때 쓴다.
argument-hint: "[기능] 이슈번호 (예: fever 1, attendance 2, 1)"
---

# tdd-green

`tdd-red`가 만든 stub의 `throw new NotImplementedException();`을 구현으로 바꿔 새 테스트를 모두 통과시킨다. 기존 테스트도 모두 통과해야 끝난 것이다.

입력: `$ARGUMENTS` (기능 이름을 먼저 쓰고 이슈 번호를 쓴다. 예: `fever 1`, `attendance 2`. 기능 이름은 `Docs/features/`의 폴더 이름이다. 기능 이름 없이 번호만 줄 수도 있다. 예: `1`)

## 원칙

- **테스트는 고치지 않는다.** 테스트가 틀렸다고 생각되면(시나리오와 다르거나, 시그니처로는 통과시킬 수 없거나) **멈추고** 어떤 테스트가 왜 그런지 알린다. 고치는 일은 `test-scenarios`나 `tdd-red` 단계로 돌아가서 한다(`CLAUDE.md` 단위 테스트 규칙).
- **시그니처를 바꾸지 않는다.** `issue-{N}.md` 1장의 이름, 매개변수, 반환 타입, 예외 종류를 그대로 지킨다. `private` 도우미 메서드를 더하는 것은 된다.
- **테스트를 통과시킬 만큼만, 그러나 규칙대로 구현한다.** 테스트 값에 맞춘 꼼수(`if (count == 6)`, 상수 반환)를 쓰지 않는다. 규칙은 `spec-fixed.md`, `prd.md`의 ADR, `issue-{N}.md`의 "정한 것"을 따른다. 그 밖의 기능, 검사, 연출을 더하지 않는다.
- 이 이슈의 범위 밖(뒤 이슈의 "만드는 것", 이슈의 "이번에 하지 않는 것")은 구현하지 않는다.
- 기존 코드는 고치지 않는다. 고쳐야만 통과할 것 같으면 **멈추고** 알린다.
- 씬과 프리팹은 직접 고치지 않는다(`CLAUDE.md`: 씬·프리팹 수정은 Unity Editor에서 한다). 연결할 것을 사람이 할 일로 정리한다. 사람이 해 달라고 하면 그때 한다.
- 코드는 `CLAUDE.md`의 코드 규칙과 `.editorconfig`를 따른다. 아웃게임·UI면 `.claude/rules/outgame.md`, 인게임이면 `.claude/rules/ingame.md`도 읽는다.
- 커밋과 push는 사람이 요청할 때만 한다.
- 대화 말투는 사용자 지침을 따른다. 코드 주석은 한국어로 쓴다.

## 문서 자리

- 기능 문서는 `Docs/features/{기능}/`에 있다(`git ls-files Docs`로 대소문자를 확인한다).
- `{기능}`은 `$ARGUMENTS`에 있으면 그것을 쓴다. 그 이름의 폴더가 `Docs/features/` 아래에 없으면 **멈추고** 있는 폴더 목록을 알린다.
- 기능 이름이 없으면 `Docs/features/` 아래 `issues.md`가 있는 폴더가 하나뿐일 때만 그것을 쓴다. 둘 이상이면 **멈추고** 어느 기능인지 묻는다(`fever 1`처럼 기능 이름을 먼저 쓰라고 알린다).
- 아래 경우에는 **멈추고** 알린다.
  - `issue-{N}.md`가 없다 → 먼저 `/test-scenarios {기능} {N}`
  - 시그니처 1.1장의 stub 파일이나 시나리오에 해당하는 테스트 파일이 없다 → 먼저 `/tdd-red {기능} {N}`

## 먼저 읽을 것

- `issue-{N}.md` 전체: 시그니처, 실패하는 경우, 정한 것, 시나리오, 「Play로 확인」
- `issues.md`의 그 이슈: 만드는 것(사람이 Unity Editor에서 할 일 포함), 이번에 하지 않는 것
- `spec-fixed.md`의 규칙·데이터 장, `prd.md`의 관련 ADR
- stub 파일과 테스트 파일
- 같은 모양의 기존 구현 하나 이상: 엔티티·값 객체는 `Upgrade`, `Currency`, 기획 값 표는 `UpgradeSpecTableSO`와 `UpgradeManager`의 표 검사, UI는 `UI_UpgradeItem`

## 단계

### 1단계. 시작 상태 확인

1. `unity recompile`로 컴파일 오류가 없는지 본다.
2. EditMode 테스트를 모두 돌린다: `unity command test run --mode editor --result-only --timeout 300`.
   - 에디터가 리로드 중이라 닿지 못하면(HTTP 400) 잠시 뒤 다시 돌린다.
   - 실패하면 결과가 `Tests Failed: N of M tests failed: 이름…`으로만 나온다. 테스트별 실패 이유는 `%USERPROFILE%/AppData/LocalLow/{회사}/{제품}/TestResults.xml`의 `<failure><message>`에서 읽는다.
3. 이 이슈의 새 테스트만 실패하고, 그 이유가 모두 `NotImplementedException`인지 확인한다. 기존 테스트가 이미 실패하고 있으면 **멈추고** 알린다.

### 2단계. 도메인부터 구현

계층 아래에서 위로 구현한다: `4.Domain` → `5.Repository` → `3.Manager` → `2.UseCase` → UI. 테스트가 기대는 타입부터 한다.

- stub의 `throw new NotImplementedException();`을 지우고 구현을 넣는다. stub에 남긴 힌트 주석(`=> _rewards`, 공식)은 구현으로 바꾼 뒤 지운다.
- 실패하는 경우는 `issue-{N}.md` 1.3장의 표대로 만든다. 예외 메시지에는 무엇이 왜 틀렸는지 값과 함께 적는다(`Upgrade` 생성자처럼). NaN은 "맞는 조건의 부정"으로 거른다.
- 검증을 다른 타입에 맡기기로 정한 곳(예: 금액 검증을 `Currency` 생성자에)은 같은 검사를 다시 쓰지 않는다.
- 주석은 `CLAUDE.md`대로 클래스 위에 한 줄, 메서드 안에는 단계마다 한 줄을 단다.
- 타입 하나를 끝낼 때마다 컴파일하고 그 타입의 테스트를 돌려 본다. 한꺼번에 다 쓰고 나서 돌리지 않는다.

### 3단계. UI와 나머지 구현

- 테스트가 없는 타입(UI, 매니저 등)도 시그니처의 주석과 `issue-{N}.md`의 "정한 것", `spec-fixed.md`의 화면 흐름 장을 따라 구현한다.
- UI는 `CLAUDE.md`의 UI 규칙을 따른다: 제공된 프리팹과 자식 이름을 쓰고, 코드로 UI를 만들지 않고, 매니저 이벤트는 `Start`에서 구독하고 `OnDestroy`에서 `Instance` null 확인 뒤 해제한다. 버튼 리스너도 `OnDestroy`에서 해제한다.
- Inspector 연결이 빠졌을 때의 실패(1.3장)는 `Start`나 `Awake` 첫머리에서 바로 드러나게 한다.

### 4단계. 에셋 확인

- 시그니처 1.1장에 에셋(`*.asset`)이 있으면, 있는지와 값이 `spec-fixed.md`의 기획 값과 같은지 에셋 YAML을 읽어 확인한다.
- 없거나 값이 다르면 고치지 말고 사람이 할 일에 적는다.

### 5단계. 전체 확인

1. `unity recompile`: 컴파일 오류와 경고가 없어야 한다.
2. `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`: 통과해야 한다(pre-commit과 같다). 걸리면 고친다.
3. EditMode 테스트 전체: 새 테스트와 기존 테스트가 모두 통과해야 한다.
   - 새 테스트가 실패하면 구현을 고친다. 테스트는 고치지 않는다.
   - 같은 테스트를 세 번 고쳐도 통과하지 않거나, 테스트끼리 서로 다른 동작을 요구하면 **멈추고** 알린다.
4. 모두 통과하면 `issue-{N}.md` 2장에서 통과한 시나리오의 체크박스를 `- [x]`로 바꾼다. 「Play로 확인」의 체크박스는 건드리지 않는다.

### 6단계. 사람이 할 일 정리

Unity Editor에서 사람이 해야 할 일을 순서대로 적는다. 이슈의 "만드는 것"에서 "(사람이 Unity Editor에서)", "프리팹·씬" 항목을 옮기고, 이번 구현의 `[SerializeField]` 필드를 하나씩 어디에 연결할지 붙인다.

```
- [ ] {프리팹 또는 씬 오브젝트}에 {컴포넌트}를 붙인다
- [ ] {컴포넌트}.{필드} ← {자식 이름 또는 에셋 경로}
```

그 뒤 `issue-{N}.md`의 「Play로 확인」 항목을 그대로 보여 준다. 사람이 연결과 Play 확인을 끝낼 때까지 이 이슈는 끝나지 않은 것이다.

## Stop 훅에 대해

`.claude/hooks/domain-tests.sh`는 커밋되지 않은 `4.Domain` 변경이 있으면 멈출 때 EditMode 테스트를 돌린다. Green 단계가 끝나면 훅도 통과해야 한다. 훅이 실패를 알리면 5단계로 돌아가 구현을 고친다. 테스트는 고치지 않는다.

## 결과 보고

첫 줄에 이렇게 적는다.

```
새 테스트 N개 중 N개 통과, 기존 테스트 N개 통과
```

이어서 적는다.

- 구현한 파일과 각 파일에서 한 일 한 줄
- 구현하며 정한 것 가운데 문서에 없던 것(예외 메시지 문구, `private` 도우미). 새 규칙은 없어야 한다
- 에셋 확인 결과
- 사람이 Unity Editor에서 할 일과 「Play로 확인」 목록
- 테스트가 틀렸다고 생각되어 멈춘 것이 있으면 그 내용
- 커밋하지 않았다면 "커밋하지 않았다"고 적는다
