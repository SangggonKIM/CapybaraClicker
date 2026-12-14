using UnityEngine;
using UnityEngine.UI;

// 대상 이미지 뒤에서 숨 쉬듯 빛나는 연출. 대상 이미지가 보일 때만 빛난다.
// 순환 색을 두 개 이상 넣으면 그 색들을 차례로 오가며 빛난다(프리즘 느낌).
[RequireComponent(typeof(Graphic))]
public class UI_ImageGlow : MonoBehaviour
{
    [SerializeField] private RawImage _target;
    [SerializeField] private Color _glowColor = Color.white;
    [SerializeField] private Color[] _cycleColors = new Color[0];
    [SerializeField] private float _cycleSpeed = 0.6f;
    [SerializeField] private float _pulseSpeed = 2.5f;
    [SerializeField, Range(0f, 1f)] private float _minAlpha = 0.7f;

    private Graphic _glow;

    private void Awake()
    {
        _glow = GetComponent<Graphic>();
    }

    // 연출이라 매 프레임 색과 밝기를 바꾼다
    private void LateUpdate()
    {
        // 1단계: 대상 이미지가 없으면 빛도 끈다
        bool visible = _target != null && _target.enabled && _target.texture != null;
        _glow.enabled = visible;
        if (!visible)
        {
            return;
        }

        // 2단계: 기본 색을 고르고, 사인파로 밝기를 최소~최대 사이에서 오가게 한다
        float time = Time.unscaledTime;
        Color color = GetBaseColor(time);
        float wave = (Mathf.Sin(time * _pulseSpeed) + 1f) * 0.5f;
        color.a *= Mathf.Lerp(_minAlpha, 1f, wave);
        _glow.color = color;
    }

    // 순환 색이 있으면 시간에 따라 이웃한 두 색 사이를 섞고, 없으면 고정 색을 쓴다
    private Color GetBaseColor(float time)
    {
        int count = _cycleColors.Length;
        if (count < 2)
        {
            return _glowColor;
        }

        float position = Mathf.Repeat(time * _cycleSpeed, count);
        int from = (int)position;
        int to = (from + 1) % count;
        return Color.Lerp(_cycleColors[from], _cycleColors[to], position - from);
    }
}
