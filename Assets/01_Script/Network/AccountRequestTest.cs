using UnityEngine;

public class AccountRequestTest : MonoBehaviour
{
    private async void Start()
    {
        AccountRequest requestData = new AccountRequest("ddd@dddom.com", "qwer1234!");
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", data);

        if (response.IsSuccess)
        {
            Debug.Log(response.Body);
        }
        else
        {
            {
                Debug.Log($"{response.StatusCode}: {response.Body}");
            }
        }
    }
}
