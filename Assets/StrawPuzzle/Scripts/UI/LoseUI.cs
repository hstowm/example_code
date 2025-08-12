using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoseUI : MenuUI
{
    public Button RetryButton;
    public TMP_Text levelTitle;

    private void Awake()
    {
        RetryButton.gameObject.SetActive(false);
        RetryButton.onClick.AddListener(Close);
        GameEvent.RegisterGameEvent(GameEventType.Lose, Show);
    }

    public override void OnOpenMenu()
    {
        levelTitle.text = "Level " + (MapController.instance.indexMap+1).ToString();
        RetryButton.gameObject.SetActive(false);
    }

    public override void OnOpenComplete()
    {
        MapController.Reload();
        Invoke(nameof(EnableReloadUI), 1);
    }

    public void EnableReloadUI()
    {
        RetryButton.gameObject.SetActive(true);
    }

    public override void OnCloseMenu()
    {
        MapController.BeginPlay();
    }
}
