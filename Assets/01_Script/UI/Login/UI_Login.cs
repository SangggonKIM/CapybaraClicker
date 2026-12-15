using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면의 입력 칸, 안내 글, 로그인 버튼을 다루고, 로그인에 성공하면 로딩 화면을 보이며 게임 씬을 여는 UI.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // 씬을 비동기로 불러올 때 allowSceneActivation이 꺼져 있으면 progress는 0.9에서 멈춘다.
    private const float LoadReadyProgress = 0.9f;

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private readonly EmailSpecification _emailSpecification = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpecification = new PasswordSpecification();

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;
    private bool _isLoading;

    private void Start()
    {
        // 로그인·가입 유스케이스를 만든다
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

        // 안내 글을 비워 두고, 입력 전에는 로그인 버튼을 막는다
        _messageText.text = string.Empty;
        _loginButton.interactable = false;

        // 입력이 바뀔 때마다 검사하도록 연결하고 로그인 버튼을 연결한다
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 입력 칸과 로그인 버튼 연결을 해제한다
        _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnInputChanged(string text)
    {
        // 불러오는 중에는 버튼 상태를 건드리지 않는다
        if (_isLoading)
        {
            return;
        }

        // 1단계: 이메일 명세를 먼저 검사해, 어기면 그 이유를 보이고 버튼을 막는다
        if (!_emailSpecification.IsSatisfiedBy(_emailInput.text))
        {
            _messageText.text = _emailSpecification.ErrorMessage;
            _loginButton.interactable = false;
            return;
        }

        // 2단계: 비밀번호 명세를 검사해, 어기면 그 이유를 보이고 버튼을 막는다
        if (!_passwordSpecification.IsSatisfiedBy(_passwordInput.text))
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
            _loginButton.interactable = false;
            return;
        }

        // 3단계: 둘 다 만족하면 안내 글을 비우고 버튼을 켠다
        _messageText.text = string.Empty;
        _loginButton.interactable = true;
    }

    private async void OnLoginButtonClicked()
    {
        // 두 칸의 글자를 유스케이스에 넘겨 로그인(없으면 가입)한다
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

        // 실패하면 이유를 안내 글에 보여 주고 끝낸다
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason.Value);
            return;
        }

        // 성공하면 안내 글과 Console에 남긴다
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        // 이미 불러오는 중이면 다시 시작하지 않는다
        if (_isLoading)
        {
            return;
        }

        // 게임 씬을 불러오기 시작한다
        StartCoroutine(LoadGameSceneRoutine());
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 1단계: 불러오는 중임을 표시하고 로그인 버튼을 막는다
        _isLoading = true;
        _loginButton.interactable = false;

        // 2단계: 로그인 화면을 끄고 로딩 화면을 켠다
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        ShowProgress(0f);

        // 3단계: 게임 씬을 비동기로 불러오되, 진행률이 끝나도 바로 넘어가지 않게 한다
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);
        operation.allowSceneActivation = false;

        // 4단계: 진행률(0~0.9)을 0~1로 바꿔 보여 주며 기다린다
        while (operation.progress < LoadReadyProgress)
        {
            ShowProgress(operation.progress / LoadReadyProgress);
            yield return null;
        }

        // 5단계: 다 불러왔으니 100%를 보이고 씬을 연다
        ShowProgress(1f);
        operation.allowSceneActivation = true;
    }

    private void ShowProgress(float progress)
    {
        // 슬라이더와 글자에 같은 진행률을 보인다
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private static string GetFailMessage(AuthFailReason reason)
    {
        // 실패 이유마다 한국어 안내 글을 고른다
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "알 수 없는 이유로 실패했습니다.";
        }
    }
}
