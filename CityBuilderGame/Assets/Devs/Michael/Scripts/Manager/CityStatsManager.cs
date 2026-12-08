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
    public int level;
    public float experience;

    [Header("God Information")]
    public string chosenGod;

    [Header("City Information")]
    public int population;
    public int leaderboardRanking;
    public int cityLikes; // ideetje?

    [Header("Materials")]
    public int metal;
    public int bamboo;
    public int wood;
    public int food;

    

}
