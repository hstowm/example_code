using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;
using StrawPuzzle.Line2;
using UnityEngine.Serialization;

[Serializable]
public class GameUI
{
    public TMP_Text levelText;
    public TMP_Text timeText;

    private int minute, second;

    public void Init()
    {
        UpdateLevel();
        UpdateTime(0);
    }

    public void UpdateTime(float time)
    {
        minute = (int)(time / 60);
        second = Mathf.FloorToInt(time - minute * 60);
        if (minute > 0)
            timeText.text = string.Format("{0}:{1:00}", minute, second);
        else
        {
            timeText.text = string.Format("{0:00}", second);
        }
    }

    public void UpdateTime(string time)
    {
        timeText.text = time;
    }

    public void UpdateLevel()
    {
        levelText.text = $"Level {MapController.instance.indexMap + 1}";
    }
}

public class MapController : MonoBehaviour
{
    public static MapController instance;
    public Camera camera;
    public SpriteRenderer prefab;
    public Transform center;
    public GameUI gameUI;
    [FormerlySerializedAs("material")] public Material materialBody;
    public Sprite mapdef, mapactive;
    public SpriteRenderer border;
    [FormerlySerializedAs("materialLine")] public Material materialBorder;
    public SetExplosion Explosion;

    private List<Object2> lines = new List<Object2>();
    private Object2 selected;
    private List<SpriteRenderer> prefabs = new List<SpriteRenderer>();
    private Vector2 origin;
    public float cellsize { get; set; }
    private int col { get; set; }
    private int cameraZoom { get; set; }
    private int row { get; set; }
    private float padding { get; set; }
    private Color[] clearColors;

    internal Data.MapData mapData;

    private static int _x, _y;
    private static Vector2 relative;
    private float timeToPlay;
    private bool isDrag = false;

    public static Data.MapData MapData => instance.mapData;

    float minX, maxX, minY, maxY;

    private static bool won = false;
    private static int i = 0;

    public bool isPause { get; set; } = true;

    internal int indexMap
    {
        get { return UserController.IndexMap; }
        set { UserController.IndexMap = value; }
    }

    void GetData()
    {
        mapData = Resources.Load<Data.MapData>($"MapData{indexMap}");
        if (mapData == null)
        {
            indexMap = 0;
            GetData();
            return;
        }

        this.col = mapData.col;
        this.row = mapData.row;
        this.cameraZoom = mapData.cameraZoom;
        this.padding = mapData.padding;
        this.clearColors = Data.MapData.colors;
        this.timeToPlay = mapData.time;
        this.border.size = new Vector2(this.col + 0.5f, this.row + 0.5f);
        FitCameraToWidth();
    }

    void Awake()
    {
        instance = this;
    }

    public void Init()
    {
        StartCoroutine(OnStart());
    }

    IEnumerator OnStart()
    {
        GetData();
        yield return null;
        DrawMap();
        yield return null;
        DrawMapData();
        yield return null;
        gameUI.Init();
    }

    public void FitCameraToWidth()
    {
        var size = GetMainGameViewSize();
        var screenAspect = (float)size.x / size.y;
        camera.orthographicSize = (cameraZoom + 2 * padding) / (2f * screenAspect);
    }

    public void DrawMap()
    {
        cellsize = cameraZoom * 1f / col;
        origin.x = center.position.x + col / -2f + cellsize / 2;
        origin.y = center.position.y + row / -2f + cellsize / 2;
        var posx = origin.x;
        var posy = origin.y;
        prefabs = new List<SpriteRenderer>();
        for (int j = 0; j < row; j++)
        {
            for (int i = 0; i < col; i++)
            {
                var obj = Instantiate(prefab, transform);
                obj.size = Vector2.one * cellsize;
                obj.transform.position = new Vector3(posx, posy, 0);
                obj.gameObject.SetActive(true);
                obj.sprite = mapdef;
                prefabs.Add(obj);
                posx += cellsize;
            }

            posx = origin.x;
            posy += cellsize;
        }

        activeMaps = new bool[row*col];
        this.minX = prefabs[0].transform.position.x - cellsize / 2;
        this.maxX = this.minX + (cellsize * (col));
        this.minY = prefabs[0].transform.position.y - cellsize / 2;
        this.maxY = this.minY + (cellsize * (row));
    }

    internal Vector2 position;
    private Point point;
    private int index = -1;
    private bool[] activeMaps;
    private void Update()
    {
        if (!isPause && !won)
        {
#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0))
#else
        if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Began)
#endif
            {
                position = camera.ScreenToWorldPoint(Input.mousePosition);
                point = GetPointAt(GetRelativeIndex(position), null);
                if (point == null)
                {
                    isDrag = false;
                }
                else
                {
                    index = point.Parent.currentPoints.IndexOf(point);
                    if (index == 0)
                    {
                        isDrag = true;
                        selected = point.Parent;
                    }
                    else if (index == point.Parent.currentPoints.Count - 1)
                    {
                        point.Parent.currentPoints.Reverse();
                        for (int i = 0; i < point.Parent.currentPoints.Count - 1; i++)
                        {
                            point.Parent.currentPoints[i].SetNext(point.Parent.currentPoints[i + 1]);
                        }

                        point.Parent.SetColorGradient();
                        selected = point.Parent;
                        isDrag = true;
                    }
                    else
                    {
                        isDrag = false;
                        selected = point.Parent;
                    }
                }
            }

#if UNITY_EDITOR
            if (Input.GetMouseButtonUp(0))
#else
        if (Input.touchCount != 0 && Input.GetTouch(0).phase == TouchPhase.Ended)
#endif
            {
                if (isDrag)
                {
                    if (selected != null && selected.currentPoints != null && selected.currentPoints.Count > 0)
                    {
                        position = selected.currentPoints[0].RelativePosition;
                    }
                }
                else
                {
                    i = GetRelativeIndex(camera.ScreenToWorldPoint(Input.mousePosition));
                    if (i != -1)
                    {
                        position = GetPositionAt(i);
                    }
                }

                selected?.OnEndDrag();
                isDrag = false;
            }

            if (isDrag)
            {
                selected?.OnDrag();
            }
            else
            {
                if (selected != null)
                {
                    selected?.OnMoveObject(position);
                }
            }

            timeToPlay -= Time.deltaTime;
            if (timeToPlay <= 0)
            {
                gameUI.UpdateTime("Lose");
                Lose();
            }
            else
                gameUI.UpdateTime(timeToPlay);
        }

        activeMaps = new bool[col * row];
        foreach (var line in lines)
        {
            line.Update();
            foreach (var point in line.currentPoints)
            {
                activeMaps[point.RelativeIndex] = true;
            }
        }
        for(i = 0; i< prefabs.Count; i++ )
        {
            prefabs[i].sprite = activeMaps[i] ? mapactive : mapdef;
        }

        CheckEndGame();

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            NextStage();
            isPause = false;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            PrevStage();
            isPause = false;
        }
#endif
    }

    void DrawMapData()
    {
        foreach (var pack in mapData.packs)
        {
            Object2 obj = new Object2();
            foreach (var point in pack.points)
            {
                obj.AddPoint(point.indexPosition, clearColors[point.indexColor]);
            }

            obj.SetColorGradient();
            lines.Add(obj);
        }
    }

    Vector2 GetMainGameViewSize()
    {
#if UNITY_EDITOR
        Type T = Type.GetType("UnityEditor.GameView,UnityEditor");
        MethodInfo GetSizeOfMainGameView = T.GetMethod("GetSizeOfMainGameView",
            BindingFlags.NonPublic | BindingFlags.Static);
        return (Vector2)GetSizeOfMainGameView.Invoke(null, null);
#else
        return new Vector2(Screen.width, Screen.height);
#endif
    }

    public static int GetRelativeIndex(Vector2 position)
    {
        relative = position - instance.origin;
        _x = Mathf.RoundToInt(relative.x / instance.cellsize);
        _y = Mathf.RoundToInt(relative.y / instance.cellsize);
        if (_x > instance.col || _y > instance.row || _x < 0 || _y < 0)
            return -1;
        return _y * instance.row + _x;
    }

    public static Point GetPointAt(int index, Point outPoint)
    {
        foreach (var line in instance.lines)
        {
            foreach (var point in line.currentPoints)
            {
                if (point.RelativeIndex == index && point != outPoint)
                {
                    return point;
                }
            }
        }

        return null;
    }


    public static Vector2 GetPositionAt(int index)
    {
        if(index == -1)
            return Vector2.zero;
        return instance.prefabs[index].transform.position;
    }

    // private static Vector2Int cacheInt = new Vector2Int();
    public static Vector2Int GetPositionIntAt(int index)
    {
        return new Vector2Int(index % instance.col, index / instance.row);
    }

    private static int result;

    public static int GetIndexFromInt(Vector2Int input)
    {
        result = input.y * instance.row + input.x;
        return result;
    }

    public static void CheckEndGame()
    {
        if (won)
            return;
        if (instance.isPause)
            return;
        for (i = 0; i < instance.lines.Count; i++)
        {
            if (instance.lines[i].currentPoints.Count != 0)
            {
                won = false;
                return;
            }
        }

        won = true;

        Debug.Log("EndGame");
        Win();
    }

    public static bool OutOfMap(Vector3 mousePosition)
    {
        return mousePosition.x < instance.minX || mousePosition.x > instance.maxX ||
               mousePosition.y < instance.minY || mousePosition.y > instance.maxY;
    }

    public static bool IsInMap(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < instance.mapData.col && pos.y >= 0 && pos.y < instance.mapData.row;
    }

    public static void NextStage()
    {
        foreach (var e in instance.lines)
        {
            e.DestroyRender();
        }

        foreach (var VARIABLE in instance.prefabs)
        {
            Destroy(VARIABLE.gameObject);
        }

        instance.prefabs.Clear();
        instance.lines.Clear();
        instance.indexMap++;
        instance.GetData();
        instance.DrawMap();
        instance.DrawMapData();
        instance.isPause = true;
        won = false;
        instance.gameUI.UpdateLevel();
    }

    public static void PrevStage()
    {
        foreach (var e in instance.lines)
        {
            e.DestroyRender();
        }

        foreach (var VARIABLE in instance.prefabs)
        {
            Destroy(VARIABLE.gameObject);
        }

        instance.prefabs.Clear();
        instance.lines.Clear();
        instance.indexMap--;
        instance.GetData();
        instance.DrawMap();
        instance.DrawMapData();
        instance.isPause = true;
        won = false;
        instance.gameUI.UpdateLevel();
    }

    public static void BeginPlay()
    {
        instance.isPause = false;
        GameEvent.TriggerGameEvent(GameEventType.Play);
    }

    public static void Pause()
    {
        instance.isPause = true;
        GameEvent.TriggerGameEvent(GameEventType.Pause);
    }

    public static void Reload()
    {
        instance.selected = null;
        foreach (var e in instance.lines)
        {
            e.DestroyRender();
        }

        instance.lines.Clear();
        instance.GetData();
        instance.DrawMapData();
        instance.isPause = true;
    }

    public void ResetMap()
    {
        foreach (var e in lines)
        {
            e.DestroyRender();
        }

        lines.Clear();
        this.timeToPlay = mapData.time;
        DrawMapData();
        isPause = false;
        pathFinder = null;
        instance.gameUI.UpdateLevel();
    }

    public static void Lose()
    {
        instance.isPause = true;
        pathFinder = null;
        GameEvent.TriggerGameEvent(GameEventType.Lose);
    }

    public static void Win()
    {
        instance.isPause = true;
        pathFinder = null;
        GameEvent.TriggerGameEvent(GameEventType.Win);
    }

    private static PathFinder pathFinder;

    public static List<Vector2Int> PathFinding(int indexStart, int indexEnd)
    {
        if (indexStart == indexEnd)
            return null;
        pathFinder = new PathFinder(instance.mapData.col, instance.mapData.row);
        // taoj block pointed
        foreach (var line in instance.lines)
        {
            foreach (var point in line.currentPoints)
            {
                pathFinder.AddBlocked(GetPositionIntAt(point.RelativeIndex));
            }
        }

        //
        return pathFinder.FindPath(GetPositionIntAt(indexStart), GetPositionIntAt(indexEnd));
    }
}

public enum CellStatus
{
    Error = -1,
    Empty = 0,
    Fill = 1
}