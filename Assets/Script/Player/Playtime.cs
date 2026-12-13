using UnityEngine;

public class Playtime : MonoBehaviour
{
    private static float currentTime;

    private void Start()
    {
        currentTime = PlayerData.Data.InfoPlayer.PlayTime;
    }
    public static void UpdatePlaytime()
    {
        currentTime += Time.deltaTime;
        PlayerData.SetPlaytime((int)currentTime);
    }
}
