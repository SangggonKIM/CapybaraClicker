using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 창을 열고 닫고, 칸 표로 휠을 채우고, 돌리기를 유스케이스에 넘긴 뒤 휠을 당첨 칸까지 돌려 결과를 보여 주는 UI
public class UI_RoulettePopup : MonoBehaviour
{
    // 휠이 멈추기 전에 도는 바퀴 수
    private const int FullTurns = 5;

    // 당첨 칸 안에서 멈추는 위치를 칸 가운데에서 흔드는 최대 각도 (칸 하나가 60도)
    private const float StopJitterDegrees = 18f;

    // 남은 횟수가 0일 때 창을 열면 보여 주는 문구
    private const string NoSpinLeftMessage = "내일 다시 방문해주세요!";

    // Panel/Wheel
    [SerializeField] private RectTransform _wheel;

    // Panel/Pin
    [SerializeField] private RectTransform _pin;

    // Wheel의 Amount0~Amount5 순서
    [SerializeField] private TextMeshProUGUI[] _amountTexts;

    // Wheel의 GemIcon0~GemIcon5 순서
    [SerializeField] private Image[] _icons;

    // 칸 보상 타입별 아이콘
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private Sprite _goldIcon;

    // SpinButton, CloseButton
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;

    // RemainingText, MessageText
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;

    // HUD의 재화 표시. 휠이 멈출 때까지 당첨 재화의 숫자를 멈춰 둔다
    [SerializeField] private UI_Currency _currencyView;

    private readonly SpinRouletteUseCase _spinUseCase = new SpinRouletteUseCase();

    // 휠이 도는 중인지 (화면 상태. 저장하지 않는다)
    private bool _isSpinning;

    // 휠이 멈출 때까지 숫자를 멈춰 둔 재화 종류
    private CurrencyType? _heldCurrency;

    private void Awake()
    {
        // 1단계: Inspector 연결을 확인한다
        if (_wheel == null || _pin == null || _spinButton == null || _closeButton == null
            || _remainingText == null || _messageText == null || _currencyView == null)
        {
            throw new InvalidOperationException("UI_RoulettePopup의 Inspector 연결이 빠졌습니다.");
        }

        if (_amountTexts == null || _amountTexts.Length != RouletteTableSO.SlotCount
            || _icons == null || _icons.Length != RouletteTableSO.SlotCount)
        {
            throw new InvalidOperationException($"UI_RoulettePopup의 Amount와 GemIcon은 각각 {RouletteTableSO.SlotCount}개여야 합니다.");
        }

        // 2단계: 버튼을 연결한다
        _spinButton.onClick.AddListener(OnSpinClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDisable()
    {
        // 도는 중에 꺼지더라도 재화 숫자가 멈춘 채 남지 않게 푼다
        ReleaseHeldCurrency();
        _isSpinning = false;
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다
        if (_spinButton != null)
        {
            _spinButton.onClick.RemoveListener(OnSpinClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }
    }

    // 창을 열고 칸 표와 남은 횟수로 화면을 그린다
    public void Open()
    {
        // 1단계: 켜고, 남은 횟수가 0이면 내일 문구를, 아니면 빈 문구를 보여 준다
        gameObject.SetActive(true);
        _messageText.text = RouletteManager.Instance.RemainingCount > 0 ? string.Empty : NoSpinLeftMessage;

        // 2단계: 칸 표로 휠 6칸을 채우고 버튼과 남은 횟수를 그린다
        FillSlots();
        Refresh();
    }

    // 창을 닫는다. 도는 중에는 닫지 않는다
    public void Close()
    {
        if (_isSpinning)
        {
            return;
        }

        gameObject.SetActive(false);
    }

    // 돌리기: 유스케이스로 결과를 확정한 뒤 휠을 당첨 칸까지 돌린다
    private void OnSpinClicked()
    {
        // 1단계: 도는 중이면 무시한다
        if (_isSpinning)
        {
            return;
        }

        // 2단계: 지난 결과 문구를 지우고, 돌릴 수 없으면 화면만 다시 그린다
        _messageText.text = string.Empty;
        if (!_spinUseCase.CanExecute())
        {
            Refresh();
            return;
        }

        // 3단계: 결과 확정, 횟수 차감, 지급을 한 번에 한다. 숫자를 미리 보이지 않게 모든 종류를 잠시 멈춘 뒤 당첨 종류만 남긴다
        HoldAll();
        if (!_spinUseCase.Execute(out int slotIndex))
        {
            ReleaseAll();
            Refresh();
            return;
        }

        RouletteSlot slot = RouletteManager.Instance.GetSlot(slotIndex);
        KeepHeldOnly(slot.CurrencyType);

        // 4단계: 버튼을 막고 휠을 돌린다
        _isSpinning = true;
        Refresh();
        StartCoroutine(SpinRoutine(slotIndex, slot));
    }

    // 감속하며 회전해 당첨 칸이 Pin 아래에 오게 멈추고, 결과 문구 뒤에 재화 숫자를 푼다
    private IEnumerator SpinRoutine(int slotIndex, RouletteSlot slot)
    {
        // 1단계: 시작 각도와 멈출 각도(시계 방향으로 여러 바퀴 + 당첨 칸 위치)를 구한다
        float startAngle = _wheel.localEulerAngles.z;
        float stopAngle = GetStopAngle(slotIndex) + UnityEngine.Random.Range(-StopJitterDegrees, StopJitterDegrees);
        float endAngle = startAngle - (FullTurns * 360f) - Mathf.Repeat(startAngle - stopAngle, 360f);
        float duration = Mathf.Max(0.01f, RouletteManager.Instance.Table.SpinDuration);

        // 2단계: 처음엔 빠르고 끝으로 갈수록 느려지게(ease-out cubic) 돌린다
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            _wheel.localEulerAngles = new Vector3(0f, 0f, Mathf.LerpUnclamped(startAngle, endAngle, eased));
            yield return null;
        }

        _wheel.localEulerAngles = new Vector3(0f, 0f, endAngle);

        // 3단계: 결과 문구를 띄운 뒤 HUD 재화 숫자를 푼다
        _messageText.text = $"{GetCurrencyName(slot.CurrencyType)} {slot.Amount}개 획득!";
        ReleaseHeldCurrency();

        // 4단계: 버튼을 다시 그린다
        _isSpinning = false;
        Refresh();
    }

    // 휠 회전값이 몇 도일 때 칸 slotIndex가 Pin 쪽을 향하는지 구한다
    private float GetStopAngle(int slotIndex)
    {
        // 1단계: 휠 안에서 칸의 방향(휠이 0도일 때)을 구한다
        Vector3 slotPosition = _amountTexts[slotIndex].rectTransform.localPosition;
        float slotAngle = Mathf.Atan2(slotPosition.y, slotPosition.x) * Mathf.Rad2Deg;

        // 2단계: 휠 가운데에서 Pin 쪽 방향을 구한다
        Vector3 toPin = _pin.position - _wheel.position;
        float pinAngle = Mathf.Atan2(toPin.y, toPin.x) * Mathf.Rad2Deg;

        // 3단계: 칸 방향을 Pin 방향으로 돌리는 회전값
        return pinAngle - slotAngle;
    }

    // 남은 횟수와 도는 중인지에 따라 RemainingText와 버튼을 다시 그린다
    private void Refresh()
    {
        RouletteManager roulette = RouletteManager.Instance;
        _remainingText.text = $"남은 횟수: {roulette.RemainingCount}/{RouletteRecord.DailySpinLimit}";
        _spinButton.interactable = !_isSpinning && roulette.CanSpin;
        _closeButton.interactable = !_isSpinning;
    }

    // 매니저 칸 표의 갯수와 보상 타입 아이콘으로 휠 6칸을 채운다
    private void FillSlots()
    {
        RouletteManager roulette = RouletteManager.Instance;
        int slotCount = Mathf.Min(RouletteTableSO.SlotCount, roulette.Table == null ? 0 : roulette.Table.Slots.Count);
        for (int i = 0; i < slotCount; i++)
        {
            // i번째 칸의 갯수와 아이콘을 칸 표 값으로 바꾼다
            RouletteSlot slot = roulette.GetSlot(i);
            if (slot == null)
            {
                continue;
            }

            _amountTexts[i].text = slot.Amount.ToString();
            _icons[i].sprite = slot.CurrencyType == CurrencyType.Gold ? _goldIcon : _gemIcon;
        }
    }

    // 모든 재화 종류의 HUD 숫자를 멈춘다
    private void HoldAll()
    {
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _currencyView.Hold((CurrencyType)i);
        }
    }

    // 모든 재화 종류의 HUD 숫자를 푼다
    private void ReleaseAll()
    {
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _currencyView.Release((CurrencyType)i);
        }

        _heldCurrency = null;
    }

    // 당첨 종류만 멈춘 채 남기고 나머지는 푼다 (오리가 버는 골드는 젬 칸일 때 계속 보인다)
    private void KeepHeldOnly(CurrencyType type)
    {
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            if ((CurrencyType)i != type)
            {
                _currencyView.Release((CurrencyType)i);
            }
        }

        _heldCurrency = type;
    }

    // 멈춰 둔 당첨 종류를 푼다
    private void ReleaseHeldCurrency()
    {
        if (_heldCurrency.HasValue && _currencyView != null)
        {
            _currencyView.Release(_heldCurrency.Value);
        }

        _heldCurrency = null;
    }

    // 결과 문구에 쓰는 재화 이름
    private static string GetCurrencyName(CurrencyType type)
    {
        return type == CurrencyType.Gold ? "골드" : "젬";
    }
}
