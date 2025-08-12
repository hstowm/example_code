using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReloadUI : MenuUI
{
    public void Reload()
    {
        MapController.Reload();
        Close();
    }
    public override void OnOpenMenu()
    {
        MapController.Pause();
    }

    public override void OnOpenComplete()
    {
    }

    public override void OnCloseMenu()
    {
        MapController.BeginPlay();
    }
}
