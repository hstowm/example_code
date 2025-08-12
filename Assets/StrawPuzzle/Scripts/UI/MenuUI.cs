using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public abstract class MenuUI : MonoBehaviour
{
    protected const float TIME_ANIM = 0.35f;
    public CanvasGroup canvasGroup;
    public Ease ease;

    public void Show()
    {
        canvasGroup.DOFade(1, TIME_ANIM).SetEase(ease).OnComplete(OnOpenComplete);
        canvasGroup.blocksRaycasts = true;
        OnOpenMenu();
    }

    public void Close()
    {
        canvasGroup.DOFade(0, TIME_ANIM).SetEase(ease).OnComplete(OnCloseMenu);
        canvasGroup.blocksRaycasts = false;
    }

    /// <summary>
    /// Call when a menu open
    /// </summary>
    public abstract void OnOpenMenu();
    /// <summary>
    /// Call when a menu open complete
    /// </summary>
    public abstract void OnOpenComplete();
    /// <summary>
    /// Call when a menu close complete
    /// </summary>
    public abstract void OnCloseMenu();
}
