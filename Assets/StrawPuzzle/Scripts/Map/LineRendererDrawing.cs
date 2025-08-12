using System.Collections.Generic;
using StrawPuzzle.Line2;
using UnityEngine;
using System.Linq;
using Unity.Mathematics;

public class LineRendererDrawing : IObjectRender
{
    private LineRenderer _lineRenderer;
    private LineRenderer _borderlineRenderer;
    List<Vector3> _smoothPoints = new List<Vector3>();
    List<Vector2> cachePosition = new List<Vector2>();
    private int i, j;
    private float t, angle;
    private Vector3 p0, p1, p2, p3;
    private Vector3 newPoint, dir;
    private const int cutmullValue = 10;
    private SkinSO skin;
    private SpriteRenderer headSprite;
    private SpriteRenderer tailSprite;


    public LineRenderer lineRenderer
    {
        get { return _lineRenderer; }
        set { _lineRenderer = value; }
    }

    public LineRendererDrawing()
    {
        ChangeSkin(0);
        tilingOffset = new Vector4(1, 1, 0, 0);
    }

    public void ChangeSkin(int skinid)
    {
        var obj = new GameObject();
        obj.name = "LineRenderer";
        _lineRenderer = obj.AddComponent<LineRenderer>();
        // Tuỳ chỉnh ngoại hình của đường
        _lineRenderer.startWidth = 0.5f;
        _lineRenderer.endWidth = 0.5f;
        _lineRenderer.useWorldSpace = true;
        _lineRenderer.material = MapController.instance.materialBody;
        _lineRenderer.numCornerVertices = 10;
        _lineRenderer.numCapVertices = 10;
        _lineRenderer.sortingOrder = 1;

        if (headSprite == null)
        {
            headSprite = new GameObject("head").AddComponent<SpriteRenderer>();
            headSprite.transform.parent = lineRenderer.transform;
            headSprite.transform.localPosition = Vector3.zero;
            headSprite.sortingOrder = 100;
        }

        if (tailSprite == null)
        {
            tailSprite = new GameObject("tail").AddComponent<SpriteRenderer>();
            tailSprite.transform.parent = lineRenderer.transform;
            tailSprite.transform.localPosition = Vector3.zero;
            tailSprite.sortingOrder = 100;
        }

        skin = Resources.Load<SkinSO>($"skin{skinid}");
        if (skin != null)
        {
            headSprite.sprite = skin.head;
            tailSprite.sprite = skin.tail;
            lineRenderer.material = skin.body;
            lineRenderer.numCapVertices = 0;
            lineRenderer.numCornerVertices = 0;
        }

        GenBorder();
    }

    public void GenBorder()
    {
        var border = new GameObject("border_linerenderer");
        border.transform.parent = lineRenderer.transform;
        _borderlineRenderer = border.AddComponent<LineRenderer>();
        _borderlineRenderer.startWidth = .6f;
        _borderlineRenderer.endWidth = .6f;
        _borderlineRenderer.useWorldSpace = true;
        _borderlineRenderer.material = MapController.instance.materialBorder;
        _borderlineRenderer.numCornerVertices = 10;
        _borderlineRenderer.numCapVertices = 10;
        _borderlineRenderer.sortingOrder = 0;
        _borderlineRenderer.startColor = new Color(1, 1, 1, 0.2f);
        _borderlineRenderer.endColor = new Color(1, 1, 1, 0.2f);
    }

    public void DrawSmoothLine(List<Point> currentPoints)
    {
        if (currentPoints == null || currentPoints.Count == 0)
        {
            lineRenderer.positionCount = 0;
            _borderlineRenderer.positionCount = 0;
            headSprite.gameObject.SetActive(false);
            return;
        }

        cachePosition = currentPoints.Select(x => x.Position).ToList();

        _smoothPoints.Clear();
        if (headSprite != null)
        {
            UpdateTransform(headSprite.gameObject, headSprite, currentPoints.First().Color, 0, 1, 0);
        }

        if (tailSprite != null)
        {
            UpdateTransform(tailSprite.gameObject, tailSprite, currentPoints.Last().Color, currentPoints.Count - 1,
                currentPoints.Count - 1, currentPoints.Count - 2);
        }

        if (currentPoints.Count == 1)
        {
            _smoothPoints.Add(cachePosition[0]);
            _smoothPoints.Add(cachePosition[0]);
            lineRenderer.positionCount = _smoothPoints.Count;
            lineRenderer.SetPositions(_smoothPoints.ToArray());
            _borderlineRenderer.positionCount = lineRenderer.positionCount;
            _borderlineRenderer.SetPositions(_smoothPoints.ToArray());
            tailSprite.gameObject.SetActive(false);
            return;
        }

        if (cachePosition.Count == 2)
        {
            cachePosition.Add(cachePosition[1]);
            cachePosition[1] = (cachePosition[0] + cachePosition[1]) / 2;
        }


        for (i = 0; i < cachePosition.Count - 1; i++)
        {
            p0 = i == 0 ? cachePosition.First() : cachePosition[i - 1];
            p1 = cachePosition[i];
            p2 = cachePosition[i + 1];
            p3 = i + 2 < cachePosition.Count ? cachePosition[i + 2] : p2;

            for (j = 0; j < cutmullValue; j++)
            {
                t = j * 1f / cutmullValue;
                newPoint = CatmullRom(p0, p1, p2, p3, t);
                _smoothPoints.Add(newPoint);
            }
        }

        _smoothPoints.Add(cachePosition.Last()); // Thêm điểm cuối
        lineRenderer.positionCount = _smoothPoints.Count;
        lineRenderer.SetPositions(_smoothPoints.ToArray());
        if (_borderlineRenderer != null)
        {
            _borderlineRenderer.positionCount = _smoothPoints.Count;
            _borderlineRenderer.SetPositions(_smoothPoints.ToArray());
        }
    }

    private Vector4 tilingOffset;
    private Vector4 bordertilingOffset;

    private void UpdateTransform(GameObject obj, SpriteRenderer render, Color color, int index, int first, int second)
    {
        tilingOffset.x = cachePosition.Count;
        _lineRenderer.material.SetVector("_Tiling", tilingOffset);
        obj.transform.position = cachePosition[index];
        render.color = color;
        if (cachePosition.Count >= 2)
        {
            dir = cachePosition[first] - cachePosition[second];

            angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            if (angle < -90 || angle > 90)
            {
                obj.transform.localScale = lat;
            }
            else
            {
                obj.transform.localScale = normal;
            }

            // Gán rotation theo trục Z
            obj.transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            headSprite.transform.localScale = normal;
        }
    }

    Vector3 normal => Vector3.one;
    private Vector3 lat = new Vector3(1, -1, 1);

    Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;

        return 0.5f * (
            2f * p1 +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t3
        );
    }

    public void DestroyObjects()
    {
        GameObject.Destroy(_lineRenderer.gameObject);
    }

    private float cellsize, currentValueGradial;


    private float linewidth = 0.05f;

    public void UpdateColor_Old(Color[] colors)
    {
        Gradient gradient = new Gradient();
        if (colors.Length == 2)
        {
            gradient.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(colors[0], 0f),
                    new GradientColorKey(colors[0], 0.5f),
                    new GradientColorKey(colors[1], 0.5f),
                    new GradientColorKey(colors[1], 1f)
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(1f, 1f)
                }
            );
        }
        else
        {
            GradientColorKey[] colorkey = new GradientColorKey[colors.Length];
            cellsize = 1f / (colors.Length - 1);
            currentValueGradial = cellsize / 2;
            colorkey[0] = new GradientColorKey(colors[0], currentValueGradial);
            for (int i = 1; i < colors.Length; i++)
            {
                currentValueGradial += cellsize;
                if (currentValueGradial > 1)
                    currentValueGradial = 1;
                colorkey[i] = new GradientColorKey(colors[i], currentValueGradial);
            }

            gradient.SetKeys(
                colorkey,
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(1.0f, 0.0f),
                    new GradientAlphaKey(1.0f, 1.0f)
                }
            );
        }

        gradient.mode = GradientMode.Fixed;
        if (_lineRenderer == null)
            return;
        lineRenderer.colorGradient = gradient;
        // bordertilingOffset = new Vector4(colors.Length - 1, 1, 0, 0);
        // _borderlineRenderer.material.SetVector("_Tiling", bordertilingOffset);
    }


    public void UpdateColor(Color[] colors)
    {
        if(_lineRenderer == null)
            return;
        Material material = _lineRenderer.material;
        string path = "_Color{0}";
        material.SetFloat("_SegmentCount", colors.Length);
        for (i = 0; i < colors.Length; i++)
        {
            material.SetColor(string.Format(path, i), colors[i]);
        }

        for (i = colors.Length; i < 8; i++)
        {
            material.SetColor(string.Format(path, i), colors.Last());
        }
        float[] uv = new float[8];
        uv[0] = 1f / colors.Length - 0.1f;
        for (int i = 1; i < colors.Length - 1; i++)
        {
            uv[i] = 1f/ colors.Length;
        }
        uv[colors.Length - 1] = 1f/colors.Length - 0.1f;
        float4 uv0 = new float4(uv[0], uv[1], uv[2], uv[3]);
        float4 uv1 = new float4(uv[4], uv[5], uv[6], uv[7]);
        material.SetVector("_SegmentSizes0", uv0);
        material.SetVector("_SegmentSizes1", uv1);
    }
}