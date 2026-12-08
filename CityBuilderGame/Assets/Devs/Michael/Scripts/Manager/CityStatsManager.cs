using System.Security.Cryptography;
using UnityEngine;

public class CityStatsManager : MonoBehaviour
{
    public static CityStatsManager instance;
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // alleen variablen - connecties gaat vanaf de buildings
    [Header("Player Information")]
    public int level = 1;
    public float experience = 0;

    [Header("God Information")]
    public string chosenGod;

    [Header("City Information")]
    public int population;
    public int leaderboardRanking;
    public int cityLikes = 0; // ideetje?

    [Header("Materials")] // later bepalend
    public int metal;
    public int bamboo;
    public int wood;
    public int food;

}
