---
paths:
  - "Assets/01_Script/Ingame/**"
---

## 인게임 구조

카피바라를 때리는 흐름은 `Assets/01_Script/Ingame` 아래에서 이어진다.

- 타격 입구: `Capybara.Hit(damage, hitPosition, clickType)`. 때리는 쪽은 둘이다.
  - `Clicker`: 포인터를 뗀 자리에 카피바라 콜라이더가 있으면 `UpgradeManager.ClickPower`로 `ClickType.Manual` 타격
  - `AutoClicker`: 오리가 `_interval`마다 `UpgradeManager.AutoPower`로 `ClickType.Auto` 타격
- `Capybara.Hit`이 하는 일: `CurrencyManager.Add`로 대미지만큼의 골드(`Currency`)를 올리고, 값을 `ClickInfo`(`Damage`, `HitPosition`, `ClickType`, 읽기 전용 struct)로 묶어 `FeedbackContainer.Play`에 넘긴다.
- 재화와 업그레이드는 아웃게임 소관이다. 인게임은 그 매니저를 부르기만 하고, 구조 규칙은 `.claude/rules/outgame.md`를 따른다.
- 피드백: `FeedbackContainer`가 자신과 자식의 `IFeedback`을 `Awake`에서 모아 `Play(ClickInfo)`로 차례로 재생한다. 새 연출은 `Assets/01_Script/Ingame/Feedback`에 `IFeedback` 구현체 하나로 만들어 Capybara의 `FeedbackContainer` 아래 자식에 붙인다. 피드백은 연출만 하고 서로·`Capybara`·`CurrencyManager` 같은 매니저를 참조하지 않는다.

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
