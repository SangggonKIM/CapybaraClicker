using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;

public enum CalculationType
{
    add,
    sub,
    mul,
    div,
}

public class UI_Calculate : MonoBehaviour
{
    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";
    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;


    private void Start()
    {
        _addButton.onClick.AddListener(() => OnCalculateButtonClicked(CalculationType.add));
        _subButton.onClick.AddListener(() => OnCalculateButtonClicked(CalculationType.sub));
        _mulButton.onClick.AddListener(() => OnCalculateButtonClicked(CalculationType.mul));
        _divButton.onClick.AddListener(() => OnCalculateButtonClicked(CalculationType.div));
    }

    public void OnCalculateButtonClicked(CalculationType calculationType)
    {
        if (_number1Input.text == "" || _number2Input.text == "") return;

        int number1 = int.Parse(_number1Input.text);
        int number2 = int.Parse(_number2Input.text);

        if (calculationType == CalculationType.div && number2 == 0)
        {
            _resultText.text = "error";
            return;
        }

        StartCoroutine(GetText(number1, number2, calculationType));
    }


    private IEnumerator GetText(int number1, int number2, CalculationType calculationType)
    {
        // HTTP(문자열 전송 약속) 웹 서버는
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고있다.

        string finalUrl = $"{_url}/{calculationType}?number1={number1}&number2={number2}";

        // 1. 주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 2. 요청을 보낸다. 응답을 비동기로 기다린다.
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면  이유를 확인한다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다: {request.result}, {request.error}");
            yield break;
        }

        // HTTP 요청에 대한 응답 코드 확인
        // 성공: 200번대
        // 나의 실패: 400번대
        // 너의 실패: 500번대
        Debug.Log(request.responseCode);

        // 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);

        _resultText.text = request.downloadHandler.text;
    }
}