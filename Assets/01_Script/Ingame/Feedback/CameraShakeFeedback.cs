using DG.Tweening;
using UnityEngine;

// 수동 클릭으로 카피바라를 때리면 카메라를 흔드는 피드백
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("카메라")]
    [SerializeField] private Transform _cameraTransform;

    [Header("흔들기 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.2f;
    [SerializeField] private int _shakeVibrato = 20;
    [SerializeField] private float _shakeRandomness = 90f;
    [SerializeField] private bool _shakeFadeOut = true;

    private Vector3 _originalPosition;
    private bool _isReady;

    private void Awake()
    {
        // 카메라 칸이 비어 있으면 오류를 남기고 재생하지 않는다
        if (_cameraTransform == null)
        {
            Debug.LogError($"{name}의 CameraShakeFeedback에 Camera Transform이 연결되지 않았습니다.", this);
            return;
        }

        // 흔들기가 끝난 뒤 돌아올 기준 위치를 기억한다
        _originalPosition = _cameraTransform.localPosition;
        _isReady = true;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 준비되지 않았거나 수동 클릭이 아니면 흔들지 않는다
        if (!_isReady || clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 진행 중인 흔들기를 끊고 기준 위치에서 다시 시작한다
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 2D 화면이라 X, Y로만 흔든다
        Vector3 strength = new Vector3(_shakeStrength, _shakeStrength, 0f);
        _cameraTransform.DOShakePosition(_shakeDuration, strength, _shakeVibrato, _shakeRandomness, false, _shakeFadeOut);
    }
}
