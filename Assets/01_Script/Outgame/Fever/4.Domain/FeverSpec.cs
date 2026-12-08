using System;
using UnityEngine;

// 피버가 시작되는 클릭 수와 피버 시간 기획 값을 담는 클래스
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _requiredClicks;
    [SerializeField] private float _duration;

    // 피버가 시작되는 클릭 수
    public int RequiredClicks => _requiredClicks;

    // 피버 시간(초)
    public float Duration => _duration;
}
