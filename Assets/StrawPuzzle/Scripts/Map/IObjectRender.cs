using System.Collections.Generic;
using StrawPuzzle.Line2;
using UnityEngine;

public interface IObjectRender
{
     void DrawSmoothLine(List<Point> currentPoints);
     void DestroyObjects();
     void UpdateColor(Color[] colors);
}
