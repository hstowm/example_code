using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class WinUI : MenuUI
{
    public Button NextButton;
    public TMP_Text levelTitle;

    private void Awake()
    {
        NextButton.gameObject.SetActive(false);
        NextButton.onClick.AddListener(Close);
        GameEvent.RegisterGameEvent(GameEventType.Win, Show);
    }

    public override void OnOpenMenu()
    {
        levelTitle.text = "Level " + (MapController.instance.indexMap+1).ToString();
        NextButton.gameObject.SetActive(false);
    }

    public override void OnOpenComplete()
    {
        MapController.NextStage();
        Invoke(nameof(EnableReloadUI), 1);
    }

    public void EnableReloadUI()
    {
        NextButton.gameObject.SetActive(true);
    }

    public override void OnCloseMenu()
    {
        MapController.BeginPlay();
    }
}