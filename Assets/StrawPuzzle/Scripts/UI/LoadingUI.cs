using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingUI : MenuUI
{
    public MenuUI nextMenuUI;

    public override void OnOpenMenu()
    {
        MapController.instance.Init();
    }

    public override void OnOpenComplete()
    {
        Invoke(nameof(Close), 1);
    }

    public override void OnCloseMenu()
    {
        nextMenuUI.Show();
    }
}