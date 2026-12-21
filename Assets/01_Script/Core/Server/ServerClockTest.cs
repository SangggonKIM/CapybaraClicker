using System;
using UnityEngine;

public class ServerClockTest : MonoBehaviour
{
    private async void Start()
    {
        DateTime now = DateTime.Now;

        Debug.Log($"기기: {now}");
    }
}