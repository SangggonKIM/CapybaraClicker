using System;
using System.Collections;
using Cysharp.Threading.Tasks;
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
    [SerializeField] private GameObject _failPopup;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _quitButton;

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

        // 실패 팝업은 숨겨 두고 재시작·종료 버튼을 연결한다
        _failPopup.SetActive(false);
        _restartButton.onClick.AddListener(OnRestartButtonClicked);
        _quitButton.onClick.AddListener(OnQuitButtonClicked);

        // 데이터 불러오기 재시도 알림을 구독한다
        PlayerDataManager.Instance.OnLoadRetrying += OnLoadRetrying;
    }

    private void OnDestroy()
    {
        // 입력 칸과 로그인 버튼 연결을 해제한다
        _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        _restartButton.onClick.RemoveListener(OnRestartButtonClicked);
        _quitButton.onClick.RemoveListener(OnQuitButtonClicked);

        // 매니저가 남아 있으면 재시도 알림 구독을 해제한다
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnLoadRetrying -= OnLoadRetrying;
        }
    }

    private void OnLogInRetrying(int retryNumber)
    {
        // 서버에 다시 연결하는 중이며 몇 번째 재시도인지 안내 글에 보여 준다
        _messageText.text = $"서버에 다시 연결하는 중... ({retryNumber}/{ServerRetryPolicy.MaxRetryCount})";
    }

    private void OnLoadRetrying(int retryNumber)
    {
        // 몇 번째 재시도인지 안내 글에 보여 준다
        _messageText.text = $"데이터를 다시 불러오는 중... ({retryNumber}/{ServerRetryPolicy.MaxRetryCount})";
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
        // 이미 로그인이나 불러오기가 진행 중이면 다시 시작하지 않는다
        if (_isLoading)
        {
            return;
        }

        // 결과가 올 때까지 입력 칸과 로그인 버튼을 막는다
        SetInputLocked(true);
        _messageText.text = "로그인 중...";

        // 두 칸의 글자를 유스케이스에 넘겨 로그인(없으면 가입)한다. 서버에 닿지 못하면 유스케이스가 재시도 규칙대로 다시 시도한다
        AuthResult result;
        try
        {
            result = await _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text, OnLogInRetrying, this.GetCancellationTokenOnDestroy());
        }
        catch (OperationCanceledException)
        {
            // 화면이 사라져 재시도를 멈춘 것이므로 아무것도 하지 않는다
            return;
        }
        catch (ServerRequestException e) when (ServerRetryPolicy.IsRetryable(e.StatusCode))
        {
            // 재시도까지 모두 실패했으면 입력을 막아 둔 채 재시작·종료 팝업을 띄운다
            Debug.LogError($"로그인 요청 최종 실패: {e.Message}");
            _messageText.text = "서버에 연결하지 못했습니다.";
            _failPopup.SetActive(true);
            return;
        }
        catch (Exception e)
        {
            // 다시 보내도 결과가 같은 예상하지 못한 응답이면 안내하고 입력을 다시 연다
            Debug.LogError($"로그인 요청 실패: {e.Message}");
            _messageText.text = "로그인에 실패했습니다.";
            SetInputLocked(false);
            return;
        }

        // 실패하면 이유를 안내 글에 보여 주고 입력을 다시 연다
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason.Value);
            SetInputLocked(false);
            return;
        }

        // 성공하면 안내 글과 Console에 남긴다
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;

        // 플레이어 데이터를 불러온다. 실패하면 매니저가 재시도 규칙대로 다시 시도하고, 이 화면이 사라지면 기다림을 멈춘다
        PlayerDataLoadResult loadResult;
        try
        {
            loadResult = await PlayerDataManager.Instance.LoadAsync(this.GetCancellationTokenOnDestroy());
        }
        catch (OperationCanceledException)
        {
            // 화면이 사라져 재시도를 멈춘 것이므로 아무것도 하지 않는다
            return;
        }

        // 재시도까지 모두 실패하면 응답 코드를 남기고, 입력을 막아 둔 채 재시작·종료 팝업을 띄운다.
        // 빈 데이터로 서버를 덮어쓰지 않도록 새 데이터로 시작하지는 않는다
        if (!loadResult.IsSuccess)
        {
            Debug.LogError($"플레이어 데이터 불러오기 최종 실패: 응답 코드 {loadResult.StatusCode}");
            _messageText.text = "데이터를 불러오지 못했습니다.";
            _failPopup.SetActive(true);
            return;
        }

        // 로딩 화면을 보이며 게임 씬을 불러온다
        StartCoroutine(LoadGameSceneRoutine());
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 1단계: 입력은 로그인 버튼을 누를 때 이미 막혔으므로, 로그인 화면을 끄고 로딩 화면을 켠다
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        ShowProgress(0f);

        // 2단계: 게임 씬을 비동기로 불러오되, 진행률이 끝나도 바로 넘어가지 않게 한다
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);
        operation.allowSceneActivation = false;

        // 3단계: 진행률(0~0.9)을 0~1로 바꿔 보여 주며 기다린다
        while (operation.progress < LoadReadyProgress)
        {
            ShowProgress(operation.progress / LoadReadyProgress);
            yield return null;
        }

        // 4단계: 다 불러왔으니 100%를 보이고 씬을 연다
        ShowProgress(1f);
        operation.allowSceneActivation = true;
    }

    private void OnRestartButtonClicked()
    {
        // 앱 자체는 다시 켤 수 없으므로, 지금 씬(로그인 씬)을 처음부터 다시 불러온다
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnQuitButtonClicked()
    {
        // 게임을 종료한다. 에디터에서는 Play만 멈춘다
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetInputLocked(bool locked)
    {
        // 진행 중 표시를 바꾼다(입력 검사와 중복 클릭이 이 값을 본다)
        _isLoading = locked;

        // 입력 칸과 로그인 버튼을 함께 막거나 푼다. 잠긴 동안 입력이 바뀌지 않았으므로 풀 때 버튼도 바로 켠다
        _emailInput.interactable = !locked;
        _passwordInput.interactable = !locked;
        _loginButton.interactable = !locked;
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
