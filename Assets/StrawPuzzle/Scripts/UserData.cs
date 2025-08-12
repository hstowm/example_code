using System;
using UnityEngine;

public static class UserController
{
    private static UserData userData;
    public static UserData UserData => userData;

    public static void Init()
    {
        string json = PlayerPrefs.GetString("UserData", null);
        if (json == null)
        {
            userData = new UserData();
        }
        else
        {
            userData = JsonUtility.FromJson<UserData>(json);
            if (userData == null)
            {
                userData = new UserData();
            }
        }
        GameEvent.RegisterGameEvent(GameEventType.Score, GainScore);
    }

    private static void GainScore()
    {
        Coin += 20;
    }

    public static void SaveData()
    {
        PlayerPrefs.SetString("UserData",  JsonUtility.ToJson(userData));
    }
    public static int IndexMap
    {
        get
        {
            return userData.level;
        }
        set
        {
            userData.level = value;
            SaveData();
        }
    }

    public static int Coin
    {
        get
        {
            return userData.coin;
        }
        set
        {
            userData.coin = value;
            SaveData();
        }
    }
}

[Serializable]
public class UserData
{
    public int level = 0;
    public int coin = 0;
    public int skin = 0;
    public float sound = 1;
    public float music = 1;
    public float vibration = 1;
}
