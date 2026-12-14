using UnityEngine;
using UnityEngine.Networking;

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        using UnityWebRequest request = UnityWebRequest.Get("http://localhost:8000/tables/attendance_reward");
        await request.SendWebRequest();

        string jsonText = request.downloadHandler.text;
        Debug.Log(jsonText);

        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(jsonText);
        foreach (AttendanceRewardDTO reward in table.data)
        {
            Debug.Log("-----------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}