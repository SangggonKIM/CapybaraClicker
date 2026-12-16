// 데이터가 바뀐 시각을 기억해 두고, 지금 서버에 저장해야 하는지 판단하는 자동 저장 규칙 클래스.
// 마지막 변경 후 3초 동안 더 바뀌지 않으면 저장하고, 계속 바뀌더라도 첫 변경 후 10초가 지나면 저장한다.

using System;

public sealed class AutoSavePolicy
{
    // 마지막 변경 후 이만큼 조용하면 저장한다
    public const float DebounceSeconds = 3f;

    // 계속 바뀌더라도 첫 변경 후 이만큼 지나면 저장한다(오리 자동 공격처럼 변경이 끊이지 않을 때를 위한 상한)
    public const float MaxWaitSeconds = 10f;

    private bool _isDirty;
    private float _firstChangedAt;
    private float _lastChangedAt;

    // 저장되지 않은 변경이 있는지
    public bool IsDirty => _isDirty;

    // 데이터가 바뀐 시각(초)을 기록한다.
    public void NotifyChanged(float now)
    {
        // 1단계: 잘못된 시각은 예외로 막는다
        ValidateTime(now);

        // 2단계: 저장 후 첫 변경이면 첫 변경 시각을 기억한다
        if (!_isDirty)
        {
            _isDirty = true;
            _firstChangedAt = now;
        }

        // 3단계: 마지막 변경 시각을 갱신한다
        _lastChangedAt = now;
    }

    // 지금(초) 저장해야 하는지 돌려준다.
    public bool ShouldSave(float now)
    {
        // 1단계: 잘못된 시각은 예외로 막는다
        ValidateTime(now);

        // 2단계: 저장할 변경이 없으면 저장하지 않는다
        if (!_isDirty)
        {
            return false;
        }

        // 3단계: 마지막 변경 후 충분히 조용했거나, 첫 변경 후 최대 대기 시간이 지났으면 저장한다
        bool isQuiet = now - _lastChangedAt >= DebounceSeconds;
        bool waitedTooLong = now - _firstChangedAt >= MaxWaitSeconds;
        return isQuiet || waitedTooLong;
    }

    // 저장할 데이터를 만든(직렬화한) 순간에 부른다. 그 뒤에 생긴 변경은 다음 저장 대상이 된다.
    public void MarkSaved()
    {
        // 저장되지 않은 변경이 없는 상태로 되돌린다
        _isDirty = false;
    }

    private static void ValidateTime(float now)
    {
        // NaN이나 무한대 시각으로는 판단할 수 없다
        if (float.IsNaN(now) || float.IsInfinity(now))
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, "시각은 유한한 숫자여야 합니다.");
        }
    }
}
