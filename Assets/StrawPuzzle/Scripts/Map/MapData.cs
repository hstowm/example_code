using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace Data
{
    [CreateAssetMenu(fileName = "MapData", menuName = "CreateData/MapData", order = 1)]
    public class MapData : ScriptableObject
    {
        public int coinReward;
        public int time;
        public Difficulty difficulty;
        public int col = 5;
        public int row = 5;
        public int cameraZoom = 5;
        public float padding = 0.5f;

        public static Color[] colors = new Color[]
        {
            new Color(197 / 255f, 42 / 255f, 25 / 255f, 1),
            new Color(84 / 255f, 207 / 255f, 38 / 255f, 1),
            new Color(0, 175 / 255f, 1, 1),
            new Color(1, 194 / 255f, 0, 1),
            new Color(56 / 255f, 75 / 255, 233 / 255f, 1),
            new Color(207 / 255f, 60 / 255f, 183 / 255f, 1),
            new Color(255 / 255f, 127 / 255f, 0, 1),
            new Color(141 / 255f, 56 / 255f, 233 / 255f, 1), // tím
        };

        public List<Pack> packs;
    }

    [Serializable]
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
    }

    [Serializable]
    public class Pack
    {
        public List<Point> points;

        public Pack()
        {
            points = new List<Point>();
        }
    }

    [Serializable]
    public class Point
    {
        public int indexPosition;
        public int indexColor;
    }
}