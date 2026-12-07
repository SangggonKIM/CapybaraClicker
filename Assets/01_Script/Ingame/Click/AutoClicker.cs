using UnityEngine;

// 일정 시간마다 카피바라를 자동으로 때리는 오리의 자동 공격
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        // 씬에서 카피바라를 찾아 둔다
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 자동 공격을 처리한다
        HandleAutoClick();
    }

    private void HandleAutoClick()
    {
        // 때릴 카피바라가 없으면 멈춘다
        if (_capybara == null)
        {
            return;
        }

        // 지난 시간을 더하고 간격이 안 됐으면 기다린다
        _elapsed += Time.deltaTime;
        if (_elapsed < _interval)
        {
            return;
        }

        // 시간을 되돌리고 카피바라를 때린다
        _elapsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}
