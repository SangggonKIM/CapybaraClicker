using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

// Calculate/Add가 반환해주는 JSON <-> Class 직렬화 객체
[System.Serializable]
public class CalculateResult
{
    public float result;
}

public class UI_Calculate : MonoBehaviour
{
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }

    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";


    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;


    private void Start()
    {
        _addButton.onClick.AddListener(() => OnOperationButtonClickAsync(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClickAsync(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClickAsync(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClickAsync(OperationType.Div));
    }

    private async void OnOperationButtonClickAsync(OperationType type)
    {
        int number1 = int.Parse(_number1Input.text);
        int number2 = int.Parse(_number2Input.text);

        // 1. 결과값을 네트워크로 받아오고
        // 호출과 결과값을 기다릴수있고 UI와 분리할수도 있다.
        string result = await GetCalculateAsync(number1, number2, type);

        // 2. 그 결과값을 UI에 적용하고싶다.
        // result = "{result = 68}"
        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(result);
        _resultText.text = calculateResult.result.ToString();
    }


    private async Task<string> GetCalculateAsync(int number1, int number2, OperationType type)
    {
        // 매개변수 파라미터
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 1.  주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 2. 요청을 보낸다. 응답을 비동기로 기다린다.
        await request.SendWebRequest(); // 최종 반환 형태는 실행 중인 작업

        // 3. 요청이 실패한다면 이유를 확인하다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다: {request.result}, {request.error}");
            return null;
        }

        return request.downloadHandler.text;
    }
}
