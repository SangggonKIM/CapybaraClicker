---
name: add-feedback
description: IFeedback을 구현하는 새 피드백(타격 연출) 컴포넌트를 Assets/01_Script/Ingame/Feedback/에 추가한다. "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기"처럼 카피바라를 때릴 때 나오는 새 연출을 만들 때 쓴다.
---

# add-feedback

카피바라를 때릴 때 재생되는 연출을 `IFeedback` 구현체 하나로 추가한다. `FeedbackContainer`가 자신과 자식에 붙은 `IFeedback`을 모아 재생하므로, 새 연출은 컴포넌트 파일 하나만 만들어 붙이면 된다.

## 먼저 읽을 것

작업 전에 아래를 읽는다.

- `CLAUDE.md`: 코드 규칙(네이밍, 중괄호, 한국어 주석), UI·매니저 분리 규칙, 범위
- `Assets/01_Script/Ingame/Feedback/IFeedback.cs`: 연출이 구현할 약속. 지금은 `void Play(ClickInfo clickInfo)`다.
- `Assets/01_Script/Ingame/Feedback/FeedbackContainer.cs`: 피드백을 모으고 재생하는 방식
- 같은 폴더의 기존 피드백(`FlashFeedback`, `ScaleFeedback`, `SoundFeedback` 등): 필드 배치와 Tween 처리 방식
- `Assets/01_Script/Ingame/Click/ClickInfo.cs`: `Play`로 넘어오는 값(`Damage`, `HitPosition`, `ClickType`)

`IFeedback`의 메서드 이름과 매개변수는 파일에 적힌 그대로 따른다. 이 문서와 다르면 파일이 맞다.

## 작업 순서

1. **필요한 것 확인**: `Play`의 매개변수(`ClickInfo`의 어떤 값을 쓰는지)와 새 연출에 필요한 참조, 조절값을 정리한다. 애매하면 사용자에게 묻는다.
2. **기존 파일을 바꿔야 하는지 판단**: 새 연출이 `Capybara`, `FeedbackContainer`, `IFeedback`, `CurrencyManager`·`UpgradeManager` 같은 매니저, 기존 피드백 중 하나라도 바꿔야만 동작하면 **파일을 만들기 전에 멈추고** 무엇을 왜 바꿔야 하는지 알린다. 사용자의 승인 없이 고치지 않는다.
3. **파일 만들기**: `Assets/01_Script/Ingame/Feedback/<이름>Feedback.cs` 하나만 만든다. 클래스 이름은 파일 이름과 같다.
4. **검사**:
   - `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 돌린다. 규칙 위반이 나오면 고치고 다시 돌린다.
   - Unity CLI(unity-editor-mcp)가 연결돼 있으면 다시 컴파일하고 Console에 오류가 없는지 확인한다.
   - 연결이 없으면 **컴파일 미확인**이라고 보고한다. 확인한 것처럼 쓰지 않는다.

## 구현 규칙

- `Play`는 연출만 한다. 골드나 게임 데이터를 바꾸지 않는다.
- 다른 피드백, `Capybara`, `CurrencyManager` 같은 매니저를 참조하지 않는다. 필요한 값은 `Play`로 넘어온 `ClickInfo`에서만 얻는다.
- 조절값(시간, 세기, 색 등)은 기본값을 둔 `[SerializeField] private _camelCase` 필드로 둔다. public 필드를 쓰지 않는다.
- 고정된 참조(컴포넌트, 렌더러 등)는 `Awake`에서 한 번만 찾아 두고, `Play`에서 매번 찾지 않는다. `Awake`에도 `private`을 적는다.
- 같은 대상에 Tween을 다시 시작하면 이전 Tween을 `DOKill()`로 끊고, 기준값(원래 색, 원래 스케일, 원래 위치)으로 되돌린 뒤 시작한다. 연타해도 값이 어긋나지 않아야 한다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 `Debug.LogError`로 어느 오브젝트의 어느 칸이 비었는지 알리거나, `[RequireComponent]`로 막는다.
- 씬과 프리팹은 건드리지 않는다. 컴포넌트를 붙이고 칸을 연결하는 일은 사용자가 Unity Editor에서 한다.
- 코드 스타일은 `CLAUDE.md`를 따른다: PascalCase 클래스·메서드, 중괄호는 새 줄, 클래스 위에 무엇을 하는 클래스인지 한국어 한 줄, 메서드 안에는 단계마다 한국어 한 줄.
- 요청에 없는 기능은 추가하지 않는다. 풀링, 설정 파일, 이벤트 같은 것을 미리 만들지 않는다.

## 보고할 것

작업이 끝나면 아래를 짧게 보고한다.

- **파일 변경**: 새로 만든 파일, 기존 파일 변경 여부(바꾸지 않았으면 "없음"이라고 쓴다)
- **검사 결과**: `dotnet format` 결과, Unity Console 확인 여부(미확인이면 미확인이라고 쓴다)
- **Unity에서 할 일**: 컴포넌트를 붙일 오브젝트(보통 Capybara의 `FeedbackContainer` 아래 자식), 연결할 Inspector 칸, Play 모드에서 카피바라를 눌렀을 때 보여야 할 동작

커밋과 push는 사용자가 요청할 때만 한다.
