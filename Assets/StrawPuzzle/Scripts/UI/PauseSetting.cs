using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseSetting : MenuUI
{
    public static PauseSetting instance;
    
    public Toggle musicToggle;
    public Toggle soundToggle;
    public Toggle virationToggle;
    public GameObject soundOn;
    public override void OnOpenMenu()
    {
        MapController.Pause();
        musicToggle.isOn = UserController.UserData.music == 0 ? true : false;
        soundToggle.isOn = UserController.UserData.sound == 0 ? true : false;
        virationToggle.isOn = UserController.UserData.vibration == 0 ? true : false;
        musicToggle.onValueChanged.AddListener(value =>
        {
            UserController.UserData.music = value ? 0 : 1;
        });
        soundToggle.onValueChanged.AddListener(value =>
        {
            UserController.UserData.sound = value ? 0 : 1;
            soundOn.SetActive(!value);
        });
        virationToggle.onValueChanged.AddListener(value =>
        {
            UserController.UserData.vibration = value ? 0 : 1;
        });
    }

    public override void OnOpenComplete()
    {
    }

    public override void OnCloseMenu()
    {
        musicToggle.onValueChanged.RemoveAllListeners();
        soundToggle.onValueChanged.RemoveAllListeners();
        virationToggle.onValueChanged.RemoveAllListeners();
        MapController.BeginPlay();
        UserController.SaveData();
    }
}
