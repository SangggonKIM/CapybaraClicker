---
paths:
  - "Assets/01_Script/Outgame/**"
  - "Assets/01_Script/UI/**"
---

## 아웃게임 구조

인게임 밖에서 쌓이는 상태(재화, 업그레이드, 앞으로 만들 계정·출석 같은 것)는 모두 이 구조를 따른다.

### 폴더

- 도메인 하나가 `Assets/01_Script/Outgame/<도메인>` 폴더 하나다. 그 안에 계층 번호를 붙인 폴더를 둔다: `2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository`. 쓰지 않는 계층 폴더는 만들지 않는다.
- 1번 계층(화면)은 `Assets/01_Script/UI/<도메인>`에 둔다. 클래스 이름은 `UI_` 접두사를 붙인다.
- 새 도메인이 다른 도메인의 `4.Domain` 타입(예: `Currency`)을 쓰는 것은 되지만, 다른 도메인의 `5.Repository`는 건드리지 않는다.

### 다섯 계층

| 계층 | 하는 일 |
| --- | --- |
| 1.Presentation(UI) | 매니저 이벤트를 구독해 바뀔 때만 화면을 다시 그리고, 버튼 입력을 유스케이스나 매니저에 넘긴다. 규칙은 판단하지 않는다. |
| 2.UseCase | 매니저 둘 이상에 걸친 하나의 일(예: 비용 빼기 + 레벨 올리기)의 순서와 "할 수 있는가" 판단을 맡는다. 상태를 들고 있지 않는다. |
| 3.Manager | 한 도메인의 현재 상태를 들고, 바꾸고, 저장소에 맡기고, `event Action`으로 알린다. UI를 모른다. `SingletonBehaviour<T>`를 상속한다. |
| 4.Domain | 값 객체, 엔티티, 종류 enum, 기획 값, 저장소 인터페이스. 규칙의 본체이며 Unity 씬과 다른 계층을 모른다. |
| 5.Repository | 저장소 인터페이스의 실제 구현(PlayerPrefs, 나중의 서버). 저장 형식과 읽을 수 없는 값의 처리만 맡는다. |

### 참조 방향

- 위에서 아래로만 본다: UI → UseCase → Manager → Domain. 아래 계층은 위 계층을 참조하지 않는다. 매니저끼리도 서로 참조하지 않는다(둘 이상이 엮이면 유스케이스가 맡는다).
- `5.Repository`는 `4.Domain`의 인터페이스를 구현하고, 매니저는 인터페이스 타입으로만 들고 있다.
- 예외 1: UI는 값을 읽고 이벤트를 구독하기 위해 유스케이스를 거치지 않고 매니저를 직접 본다. 값을 바꾸는 일은 규칙이 있으면 유스케이스를 거친다.
- 예외 2: 매니저는 `Awake`에서 저장소 구현체를 `new`로 만들어 인터페이스에 넣는다. 구현체 이름을 아는 곳은 여기뿐이다.
- 예외 3: 인게임 코드는 아웃게임 매니저를 직접 부를 수 있다(`CurrencyManager.Add`, `UpgradeManager.ClickPower`). 반대로 아웃게임이 인게임을 참조하지 않는다.

### 구성 요소

- **값 객체**(`4.Domain`, `readonly struct`): 만든 뒤 바뀌지 않고 값이 같으면 같은 것이다. 생성자에서 잘못된 값(NaN, 음수, 정의되지 않은 종류)을 예외로 막아 "만들어진 값은 늘 올바르다"를 지키고, 연산은 새 값을 돌려준다.
- **엔티티**(`4.Domain`, `class`): 종류 같은 식별자로 구별하고 레벨처럼 시간에 따라 바뀌는 상태를 가진다. 상태는 `private set`으로 자기 메서드로만 바꾸고, 바깥에는 읽기 전용 인터페이스(`IReadOnly…`)로 내보낸다. 생성자에서 기획 값과 상태가 말이 되는지 검증한다.
- **기획 값**(`4.Domain`): `[Serializable]` 클래스와 `ScriptableObject` 표로 `Assets/07_Data`에 두고, 코드에서는 읽기만 한다. 바뀌는 값은 담지 않는다.
- **저장소**(인터페이스는 `4.Domain`, 구현은 `5.Repository`): 도메인 타입을 받고 돌려준다. 저장된 값이 없거나 깨졌으면 예외 대신 기본값(0)을 돌려주고, 바뀐 항목 하나만 저장한다.
- **유스케이스**(`2.UseCase`, 일반 클래스): `CanExecute`로 가능 여부를, `Execute`로 실행을 나눈다. `Execute`는 불가능하면 아무것도 바꾸지 않고 `false`를 돌려주며, 결과는 매니저 이벤트로 화면에 퍼진다.

### 이 구조를 따르는 도메인

| 도메인 | 계층 |
| --- | --- |
| 재화(Currency) | Manager, Domain(`Currency` 값 객체), Repository. 유스케이스 없음 |
| 업그레이드(Upgrade) | UseCase(구매), Manager, Domain(`Upgrade` 엔티티, `UpgradeSpec`), Repository |

- 재화는 `CurrencyManager`(`Add`, `TrySpend`)로만 바꾼다. 화면은 `OnCurrencyChanged`를 구독해 바뀔 때만 다시 그리고, `Update`에서 값을 읽지 않는다.
- `ClickPower`, `AutoPower`는 `UpgradeManager`가 레벨에서 읽을 때마다 계산하며 저장하지 않는다.
