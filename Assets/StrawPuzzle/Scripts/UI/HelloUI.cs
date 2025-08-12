using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HelloUI : MenuUI
{
    public Image bg;
    public TMP_Text text;
    public override void OnOpenMenu()
    {
        text.text = MapController.MapData.difficulty.ToString();
        bg.DOFade(0, TIME_ANIM).SetDelay(TIME_ANIM);
    }

    public override void OnOpenComplete()
    {
        Invoke(nameof(Close), 1);
    }

    public override void OnCloseMenu()
    {
        MapController.BeginPlay();
    }
}
