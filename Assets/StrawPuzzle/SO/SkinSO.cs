using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ CreateAssetMenu(fileName = "Skin", menuName = "CreateData/Skin", order = 1)]
public class SkinSO : ScriptableObject
{
    public Sprite head, tail;
    public Material body;
} 