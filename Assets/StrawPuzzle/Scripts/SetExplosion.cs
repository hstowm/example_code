using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetExplosion : MonoBehaviour
{
    public ParticleSystem  snake, spark, bubble, glow;
    private ParticleSystem.MinMaxGradient u2;
    private ParticleSystem.ColorOverLifetimeModule c1, c2;
    private Gradient g1 = new Gradient();
    private Renderer renderer;
    private Color colorGrow = new Color(0, 0, 0, 0.73f);
    private bool isStart = false;
    private void Init()
    {
        c1 = snake.colorOverLifetime;
        c2 = spark.colorOverLifetime;
        renderer = bubble.GetComponent<Renderer>();
        isStart = true;
    }

    private void SetColor(Color color)
    {
        if(!isStart) return;
        // snake
        g1.SetKeys(new GradientColorKey[] {
                new GradientColorKey(Color.white, 0.0f),
                new GradientColorKey(color, 0.36f),
                new GradientColorKey(color, 1.0f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(0.0f, 1.0f)
            });
        c1.color = g1;
        // spark
        c2.color = color;
        // bubble
        renderer.material.SetColor("_InnerColor", color);
        renderer.material.SetColor("_RimColor", color);
        // glow
        glow.startColor = color - colorGrow;
    }

    private void Play()
    {
        snake.Play();
        Invoke("Close", 2f);
    }

    private void Close()
    {
        snake.Stop();
        gameObject.SetActive(false);
    }

    public static void AddExplosion(Color color, Vector3 position)
    {
        SetExplosion target = null;
        foreach (var item in pooling)
        {
            if(item.gameObject.activeSelf) continue;
            target = item;
            break;
        }

        if (target == null)
        {
            target = Instantiate(MapController.instance.Explosion);
            target.Init();
            pooling.Add(target);
        }
        target.gameObject.SetActive(true);
        target.transform.position = position;
        target.SetColor(color);
        target.Play();
    }


    private static List<SetExplosion> pooling = new List<SetExplosion>();
}
