# 이슈 1. 출석 창을 열고 7일 보상 보기

`issues.md`의 이슈 1을 구현하기 전에 정한 시그니처와 테스트 시나리오다. 규칙과 수치는 `spec-fixed.md`가 기준이다.

## 1. 시그니처

### 1.1 파일

| 파일 자리 | 타입 | 하는 일 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` | `[Serializable] class` | 칸 하나의 보상(재화 종류 + 금액)을 담고 `Currency`로 바꾼다 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` | `ScriptableObject` | 7칸 보상 목록을 들고 7칸인지 검사한다 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | `MonoBehaviour` | 출석 창을 열고 닫고, 보상 표로 7칸을 채운다 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` | `MonoBehaviour` | 칸 하나에 일차, 금액, 재화 아이콘을 그린다 |
| `Assets/07_Data/AttendanceRewardTable.asset` | 에셋 (사람이 Unity Editor에서) | 1·2·4·5일차 100 골드, 3·6·7일차 5 젬 |

### 1.2 멤버

```csharp
// 4.Domain/AttendanceReward.cs
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType { get; }   // => _currencyType
    public double Amount { get; }               // => _amount

    // new Currency(_currencyType, _amount). 검증은 Currency 생성자에 맡긴다
    public Currency ToCurrency();
}
```

```csharp
// 4.Domain/AttendanceRewardTableSO.cs
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards { get; }   // => _rewards

    // 칸 수가 DayCount가 아니면 몇 칸인지 적은 예외를 던진다. 금액은 검사하지 않는다
    public void Validate();
}
```

```csharp
// UI/Attendance/UI_AttendancePopup.cs
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;  // 이슈 2에서 AttendanceManager 쪽으로 옮긴다
    [SerializeField] private CanvasGroup _canvasGroup;              // 루트의 CanvasGroup. 열고 닫을 때 알파·입력을 함께 바꾼다
    [SerializeField] private Button _openButton;                    // HUD의 AttendanceButton
    [SerializeField] private Button _closeButton;                   // CloseButton
    [SerializeField] private UI_AttendanceSlot[] _slots;            // Slot1~Slot7 순서

    private void Start();      // 표 검사 → 칸 채우기 → 버튼 연결 → 닫힌 상태로 시작
    private void OnDestroy();  // 버튼 연결 해제
    public void Open();
    public void Close();
    private void FillSlots();
}
```

```csharp
// UI/Attendance/UI_AttendanceSlot.cs
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;     // Day: "{day}일차"
    [SerializeField] private TextMeshProUGUI _amountText;  // Amount: Currency.ToFormattedString()
    [SerializeField] private Image _icon;                  // Coin
    [SerializeField] private Sprite _goldIcon;             // UI_ic_gold
    [SerializeField] private Sprite _gemIcon;              // UI_ic_gem

    // day는 1~7, reward는 이미 검증된 Currency
    public void SetReward(int day, Currency reward);
}
```

### 1.3 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `AttendanceReward.ToCurrency` | 금액이 음수, NaN, Infinity | `ArgumentOutOfRangeException` (`Currency` 생성자) |
| `AttendanceReward.ToCurrency` | 재화 종류가 `Count`이거나 정의되지 않은 값 | `ArgumentOutOfRangeException` (`Currency` 생성자) |
| `AttendanceRewardTableSO.Validate` | 칸 수가 7이 아님(0, 6, 8 등) | `InvalidOperationException`, 메시지에 실제 칸 수 |
| `AttendanceRewardTableSO.Validate` | `_rewards`가 null | 0칸으로 보고 위와 같은 예외 |
| `UI_AttendancePopup.Start` | `_rewardTable`이 연결되지 않음 | `InvalidOperationException` |
| `UI_AttendancePopup.Start` | `_slots`가 7개가 아님 | `InvalidOperationException` |
| `UI_AttendanceSlot.SetReward` | `day`가 1~7 밖 | `ArgumentOutOfRangeException` |

UI 두 클래스의 실패는 Inspector 연결 실수를 Play 시작 때 Console로 드러내기 위한 것이다. EditMode 테스트 시나리오는 `4.Domain`의 두 타입만 다룬다.

### 1.4 정한 것

- `Validate()`는 칸 수만 검사한다. 금액 검증은 `Currency` 생성자에 맡긴다(`spec-fixed.md` 2.1).
- 이슈 1에서는 팝업이 보상 표를 `[SerializeField]`로 직접 받는다. 이슈 2에서 `AttendanceManager`를 거치게 바꾼다.
- 창은 프리팹 루트에 붙인 `CanvasGroup`으로 열고 닫는다. 닫을 때 `alpha = 0`, `blocksRaycasts = false`, `interactable = false`로, 열 때 그 반대로 둔다. 스크립트가 붙은 루트는 늘 켜 둬서 이슈 5의 자동 열기가 `Start`에서 돌 수 있게 한다.
  - 처음에는 자식 `Window`를 켜고 끄기로 했다. Play로 확인하다가, 루트에 있는 화면 전체 `Image`(검정, 알파 0.92, `raycastTarget` 켜짐)가 창을 닫아도 남아 HUD 입력을 가로채는 것을 찾아 바꿨다(2026-12-08).
  - `CanvasGroup`이 루트 아래를 모두 숨기므로 `Confetti`는 옮기지 않는다. 프리팹 계층과 자식 이름은 그대로 둔다.
- 칸의 `Day` 글자는 `"{day}일차"`, `Amount` 글자는 `Currency.ToFormattedString()`이고, 재화 종류는 아이콘으로 보인다.
  - 프리팹의 `Day` 글자는 `overflowMode = Linked`로 `Amount`에 이어져 있어 `Amount`를 덮어썼다. `Day`를 `Overflow`로 바꾸고 이어진 글자를 끊는다(2026-12-08).
- HUD의 `AttendanceButton`은 팝업이 `_openButton`으로 받아 `Start`에서 `AddListener`로 연결한다(`UI_UpgradeItem`과 같다).

## 2. 테스트 시나리오

테스트에서 `AttendanceReward`와 `AttendanceRewardTableSO`의 비공개 필드는 `UpgradeTests.CreateSpec`처럼 리플렉션으로 채우고, SO는 `ScriptableObject.CreateInstance`로 만든다.

### 2.1 정상

- [x] [정상] `AttendanceReward.ToCurrency` — 종류가 `Gold`, 금액이 100이면 `CurrencyType.Gold` 100을 돌려준다
- [x] [정상] `AttendanceReward.ToCurrency` — 종류가 `Gem`, 금액이 5이면 `CurrencyType.Gem` 5를 돌려준다
- [x] [정상] `AttendanceRewardTableSO.Validate` — 칸이 7개이면 예외 없이 끝난다
- [x] [정상] `AttendanceRewardTableSO.Rewards` — 1·2·4·5일차 100 골드, 3·6·7일차 5 젬으로 7칸을 넣으면 넣은 순서대로 7개를 돌려준다
- [x] [정상] `AttendanceRewardTableSO.Rewards` — 3일차가 5 젬인 표에서 3일차(인덱스 2) 보상을 `ToCurrency`로 바꾸면 `CurrencyType.Gem` 5다

### 2.2 경계

- [x] [경계] `AttendanceReward.ToCurrency` — 금액이 0이면 예외 없이 금액 0인 `Currency`를 돌려준다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 칸이 6개이면 `InvalidOperationException`이 나고 메시지에 6이 들어 있다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 칸이 8개이면 `InvalidOperationException`이 나고 메시지에 8이 들어 있다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 칸이 0개(빈 표)이면 `InvalidOperationException`이 나고 메시지에 0이 들어 있다

### 2.3 예외

- [x] [예외] `AttendanceReward.ToCurrency` — 금액이 -1이면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `AttendanceReward.ToCurrency` — 금액이 `double.NaN`이면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `AttendanceReward.ToCurrency` — 금액이 `double.PositiveInfinity`이면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `AttendanceReward.ToCurrency` — 종류가 `CurrencyType.Count`이면 `ArgumentOutOfRangeException`이 난다
- [ ] [예외] `AttendanceReward.ToCurrency` — 종류가 정의되지 않은 값 `(CurrencyType)99`이면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `AttendanceRewardTableSO.Validate` — `_rewards`가 null이면 `InvalidOperationException`이 나고 메시지에 0이 들어 있다

## 3. 완료 조건 대조

| 완료 조건 (EditMode 테스트로 확인) | 다루는 시나리오 |
| --- | --- |
| 7칸의 보상 표를 검사하면 예외 없이 통과한다 | 2.1 `Validate` 7칸 |
| 칸 수가 7이 아닌 보상 표(6칸, 8칸, 빈 표)를 검사하면 몇 칸인지 적힌 예외가 난다 | 2.2 `Validate` 6칸·8칸·0칸 |
| 금액이 음수이거나 NaN인 칸을 `Currency`로 바꾸면 예외가 난다 | 2.3 `ToCurrency` -1·NaN |
| 3일차가 5 젬인 보상 표에서 3일차 보상을 `Currency`로 바꾸면 `CurrencyType.Gem` 5가 나온다 | 2.1 `Rewards` 3일차 |
| 완료 조건 밖에서 더한 시나리오 | 2.1 `ToCurrency` 골드 100·젬 5, 2.1 `Rewards` 순서, 2.2 `ToCurrency` 금액 0, 2.3 `ToCurrency` Infinity·`Count`·정의되지 않은 종류(ac-verifier 제안), 2.3 `Validate` null |

## 4. Play로 확인

- [x] Given GameScene을 Play 중일 때, When HUD의 출석 버튼을 누르면, Then 출석 창이 열린다.
  - 처음 확인(2026-12-08)에서는 닫힌 창 루트의 화면 전체 `Image`가 클릭을 가로채 실패했다. `CanvasGroup`으로 열고 닫게 바꾼 뒤 통과했다. 창을 닫은 뒤에도 HUD 입력이 막히지 않는다.
- [x] Given 출석 창이 열려 있을 때, When `CloseButton`을 누르면, Then 창이 닫힌다.
- [x] Given 출석 창이 열려 있을 때, When 7칸을 보면, Then 칸마다 보상 표의 일차, 금액, 재화 아이콘이 보인다(1·2·4·5일차 100 골드, 3·6·7일차 5 젬).
  - 처음 확인(2026-12-08)에서는 `Day` 글자의 Linked 넘침이 `Amount`를 덮어써 금액이 비어 보였다. `Day`를 `Overflow`로 바꾼 뒤 통과했다.
- [x] Given 보상 표 에셋에서 1일차 금액을 바꿨을 때, When 다시 Play해서 창을 열면, Then 1일차 칸에 바꾼 금액이 보인다.
  - 1일차를 250으로 바꿔 확인하고 100으로 되돌렸다.
- [x] Given 세로 해상도 1080×2400일 때, When 창을 열면, Then 글자가 `LilitaOne SDF` 또는 `ONE-Mobile-POP SDF`로 보이고 칸이 화면 안에 들어온다.
