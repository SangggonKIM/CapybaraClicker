# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다.

- Unity 6000.3.22f1, URP 2D Renderer (`Assets/Settings/Renderer2D.asset`).
- UI 기준 해상도는 1080×2400이다 (HUD·UI_Login 프리팹의 Canvas Scaler, Scale With Screen Size, Match 0.5).
- 씬은 `Assets/00_Scene/GameScene.unity` 하나다.
- 빌드·테스트용 커맨드라인 명령은 정해진 것이 없다. 실행과 확인은 Unity Editor에서 한다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 대미지 플로터·이펙트 오브젝트 풀링, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 오브젝트 풀링은 자주 만들고 지우는 대미지 플로터와 이펙트에만 쓴다(`DamageFloaterPool`, `EffectPool`). 그 밖의 오브젝트로 넓히지 않는다.
- 요청에 없는 기능은 추가하지 않는다. 요청받은 범위 밖의 파일도 고치지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리의 자동 공격 | AutoClicker |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem |
| 재화 | Currency |
| 클릭 파워·자동 파워 | ClickPower, AutoPower |
| 업그레이드 | UpgradeType, UpgradeSpec |
| 계정 | Account, PlayerId |
| 출석 | AttendanceManager |

## 파일 자리

- 새 에셋은 `Assets` 아래의 기존 번호 폴더(`00_Scene`, `01_Script`, `02_Prefab`, `03_Sprite`, `04_Animation`, `05_Audio`, `06_Font`, `07_Data`)에 둔다. 스크립트는 `Assets/01_Script`, 기획 값은 `Assets/07_Data`에 둔다.
- `.editorconfig`의 코드 스타일 규칙은 `Assets/01_Script` 아래 `.cs`에만 적용된다. 검사용 프로젝트 `Tools/Lint/Lint.csproj`도 같은 폴더만 컴파일 대상으로 잡는다.
- 프리팹은 `Assets/02_Prefab`의 `Ingame`(Stage, Capybara, Duck, DamageFloater)과 `UI`(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나뉜다.
- `Assets/04_Animation`의 클립과 Animator Controller(Capybara, Duck)는 요청 없이 고치지 않는다.
- Capybara 프리팹은 루트에 Box Collider 2D가 있고, 자식 `Visual`에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `Logs`, `UserSettings`, `obj`)는 손으로 고치지 않는다. 앞의 것들은 git에서도 제외된다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고, `.meta` 파일은 에셋과 함께 관리한다(GUID 참조 유지).

## 씬 Hierarchy

GameScene은 묶음용 빈 오브젝트 `--- Manager ---`, `--- Click ---`, `--- Game ---`, `--- UI ---`, `--- Sound ---`로 나뉜다. 새 오브젝트도 맞는 묶음 아래에 둔다.

- 묶음 밖: Main Camera, Global Light 2D
- `--- Game ---`: Stage, Capybara, Duck 프리팹 인스턴스
- `--- UI ---`: HUD 프리팹 인스턴스. EventSystem 컴포넌트(InputSystemUIInputModule 포함)는 `--- UI ---` 오브젝트 자체에 붙어 있다.
- `--- Sound ---`: BGM

## 인게임 구조

카피바라를 때리는 흐름은 `Assets/01_Script/Ingame` 아래에서 이어진다.

- 타격 입구: `Capybara.Hit(damage, hitPosition, clickType)`. 때리는 쪽은 둘이다.
  - `Clicker`: 포인터를 뗀 자리에 카피바라 콜라이더가 있으면 `ClickPower`로 `ClickType.Manual` 타격
  - `AutoClicker`: 오리가 `_interval`마다 `AutoPower`로 `ClickType.Auto` 타격
- `Capybara.Hit`이 하는 일: `GameManager.AddGold`로 골드를 올리고, 값을 `ClickInfo`(`Damage`, `HitPosition`, `ClickType`, 읽기 전용 struct)로 묶어 `FeedbackContainer.Play`에 넘긴다.
- 피드백: `FeedbackContainer`가 자신과 자식의 `IFeedback`을 `Awake`에서 모아 `Play(ClickInfo)`로 차례로 재생한다. 새 연출은 `Assets/01_Script/Ingame/Feedback`에 `IFeedback` 구현체 하나로 만들어 Capybara의 `FeedbackContainer` 아래 자식에 붙인다. 피드백은 연출만 하고 서로·`Capybara`·`GameManager`를 참조하지 않는다.

| 피드백 | 하는 일 | 재생하는 클릭 |
| --- | --- | --- |
| `FlashFeedback`, `ScaleFeedback`, `SoundFeedback` | 번쩍임, 크기 변화, 소리 | Manual, Auto |
| `CameraShakeFeedback` | 카메라 흔들기 | Manual만 |
| `DamageFloaterFeedback` | 맞은 자리에 랜덤 오프셋을 더해 대미지 숫자를 띄움 | Manual, Auto |
| `EffectFeedback` | 맞은 자리에 파티클 이펙트를 재생 | Manual만 |

- 풀: `DamageFloaterPool`, `EffectPool`은 `SingletonBehaviour<T>`를 상속한 씬 오브젝트다. 프리팹과 최대 개수(`_maxCount`)를 인스펙터에서 정한다.
  - `Get()`은 쉬는 오브젝트를 꺼내고, 없으면 최대 개수까지 새로 만든다. 최대 개수에 도달하면 `null`을 돌려주고 호출한 쪽은 그 연출을 건너뛴다.
  - 대미지 플로터는 연출이 끝나면 스스로 `Release`하고, 이펙트는 풀이 `Update`에서 재생이 끝난 것을 돌려받는다. 이펙트 프리팹은 `Loop`를 끈다.
- 플로터 숫자는 `NumberExtension.ToFormattedString`(`Assets/01_Script/Core/Number`)으로 줄여 적는다.

## UI

- 제공된 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴(LiberationSans) 대신 `Assets/06_Font`의 `LilitaOne SDF`, `ONE-Mobile-POP SDF` 에셋을 쓰고, 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 활성화되어 있다(`activeInputHandler: 1`). 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown` 같은 레거시 API는 쓰지 않는다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`다. uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Capybara, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드를 쓰지 않는다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다.
- 싱글톤은 `_instance` 필드와 중복 검사를 클래스마다 직접 쓰지 말고 `SingletonBehaviour<T>`(`Assets/01_Script/Core/SingletonBehaviour.cs`)를 상속한다. 예: `public class GameManager : SingletonBehaviour<GameManager>`
  - 자식에서 `Awake`나 `OnDestroy`가 필요하면 `protected override`로 쓰고 먼저 `base.Awake()`, `base.OnDestroy()`를 부른다. 이 둘은 `private` 규칙의 예외다.
- 매니저는 UI를 모른다. 매니저(`GameManager` 등)는 UI 클래스나 TextMeshPro 같은 UI 타입을 참조하지 않는다.
  - 데이터가 바뀌면 매니저는 `public event Action` 이벤트(예: `OnCurrencyChanged`)로 알리기만 하고, UI가 그 이벤트를 구독해서 바뀔 때만 스스로 갱신한다(Observer 패턴). `Update`에서 매 프레임 값을 다시 그리지 않는다.
  - UI는 `Start`에서 구독하고 `OnDestroy`에서 해제한다. 해제할 때는 매니저가 이미 사라졌을 수 있으니 `Instance`가 null인지 확인한다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.

## 커밋

Git 훅은 Husky.Net(`dotnet-tools.json`, `core.hooksPath = .husky`)으로 걸려 있다. 훅을 `--no-verify`로 건너뛰지 않는다.

- 기능 개발은 항상 `main` 브랜치에서 진행한다. 별도 브랜치를 만들지 않고 `main`에 바로 커밋하고 push한다.
- 변경사항이 많으면 한 커밋에 몰아넣지 않고 의미 있는 작업 단위로 나눠 커밋한다. 한 커밋에는 한 가지 목적의 변경만 담고, 그 변경에 딸린 씬·프리팹·`.meta`는 같은 커밋에 둔다.

- 커밋 메시지 제목은 `type: 설명` 형식이어야 한다. 형식이 다르면 `.husky/commit-msg`가 커밋을 막는다.
  - 허용 type: `asset`, `build`, `chore`, `ci`, `docs`, `feat`, `fix`, `perf`, `refactor`, `revert`, `style`, `test`
  - `type(범위): 설명`, `type!: 설명` 형태도 통과한다.
- 기존 커밋처럼 설명은 한국어로 쓰고, 한 줄 띄운 뒤 본문에 무엇을 바꿨는지 한국어 문장으로 적는다.
  - 예: `feat: 카피바라 클릭 추가` / 본문 `카피바라를 누르면 골드를 얻도록 했습니다.`
- `.husky/pre-commit`은 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 실행한다. `Assets/01_Script` 코드가 `.editorconfig` 규칙을 어기면 커밋이 막힌다.

## 작업 확인

- 코드를 고친 뒤에는 Unity Console에 컴파일 오류가 없는지 확인한다.
- `main`에 `Assets/01_Script/**/*.cs` 변경이 push되면 `.github/workflows/gemini-commit-review.yml`이 Gemini로 커밋을 리뷰한다. 리뷰 기준은 `Docs/CodeReviewGuide.md`(`GEMINI.md`에서 불러옴)이며, 프로젝트 규칙을 바꾸면 이 문서도 함께 맞춘다.
