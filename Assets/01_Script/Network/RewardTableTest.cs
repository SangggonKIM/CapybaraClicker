using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public int amount;
}

[System.Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;
}

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        using UnityWebRequest request = UnityWebRequest.Get("http://localhost:8000/tables/attendance_reward");
        await request.SendWebRequest();

        string jsonText = request.downloadHandler.text;
        Debug.Log(jsonText);

        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(jsonText);
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log("-----------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}