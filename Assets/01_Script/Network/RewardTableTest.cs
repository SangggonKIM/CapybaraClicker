using UnityEngine;
using UnityEngine.Networking;

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        ServerResponse response = await ServerApi.GetAsync("/tables/attendance_reward");
        if (response.IsSuccess)
        {
            Debug.Log("성공!");
        }
        else
        {
            Debug.Log("실패!");
        }

        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);

        foreach (AttendanceRewardDTO reward in table.data)
        {
            Debug.Log("-----------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}
