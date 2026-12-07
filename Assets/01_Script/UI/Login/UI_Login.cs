using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면의 입력 칸, 안내 글, 로그인 버튼을 다루는 UI.
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;

    private void Start()
    {
        // 로그인·가입 유스케이스를 만든다
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

        // 안내 글을 비워 둔다
        _messageText.text = string.Empty;

        // 로그인 버튼을 연결한다
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 로그인 버튼 연결을 해제한다
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnLoginButtonClicked()
    {
        // 두 칸의 글자를 유스케이스에 넘겨 로그인(없으면 가입)한다
        AuthResult result = _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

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
