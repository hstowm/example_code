
using UnityEngine.UI;
using DG.Tweening;

public class SplashUI : MenuUI
{
    public Image splashImage;
    public Slider slider;
    
    private void Awake()
    {
        Invoke("Show", 0.5f);
    }

    public override void OnOpenMenu()
    {
        UserController.Init();
    }

    public override void OnOpenComplete()
    {
        splashImage.DOFade(0, 1f).OnComplete(() =>
        {
            splashImage.gameObject.SetActive(false);
        });
        MapController.instance.Init();
        slider.DOValue(1, 1.35f, false).SetEase(ease);
        Invoke(nameof(Close), 1.5f);
    }

    public override void OnCloseMenu()
    {
        MapController.BeginPlay();
    }
}