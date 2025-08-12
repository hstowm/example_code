using System.Collections.Generic;
using System.Linq;
using Data;
using UnityEditor;
using UnityEngine;

public class MapEditor : EditorWindow
{
    private const string MAPDATA_FORMAT = "MapData{0}";
    private const int cellSize = 50;
    private MapData map;
    private List<Data.Point> lines;
    private int mapId = 0;
    private int selectedIndex = -1;
    private bool isdrawing = false;

    private float splitRatio = 0.5f;
    private bool isDragging = false;
    private Rect dragRect;
    public List<int> arraySelected = new List<int>();


    private void OnGUI()
    {
        float windowWidth = position.width;
        float leftWidth = windowWidth * splitRatio;
        float rightWidth = windowWidth * (1 - splitRatio);
        DrawSetting();

        GUILayout.BeginHorizontal();

        // Vùng bên trái
        GUILayout.BeginVertical(GUILayout.Width(leftWidth));
        DrawMap();
        GUILayout.EndVertical();

        // Thanh kéo để điều chỉnh tỷ lệ chia
        dragRect = new Rect(leftWidth, 0, 5, position.height);
        EditorGUIUtility.AddCursorRect(dragRect, MouseCursor.ResizeHorizontal);
        if (Event.current.type == EventType.MouseDown && dragRect.Contains(Event.current.mousePosition))
        {
            isDragging = true;
        }

        if (isDragging && Event.current.type == EventType.MouseDrag)
        {
            splitRatio = Mathf.Clamp(Event.current.mousePosition.x / windowWidth, 0.2f, 0.8f);
            Repaint();
        }

        if (Event.current.type == EventType.MouseUp)
        {
            isDragging = false;
        }

        GUILayout.Space(5); // Khoảng cách giữa hai vùng

        // Vùng bên phải
        GUILayout.BeginVertical(GUILayout.Width(rightWidth));
        DrawLineData();
        GUILayout.EndVertical();
        GUILayout.EndHorizontal();
    }

    private void DrawSetting()
    {
        if (map == null)
        {
            mapId = EditorGUILayout.IntField("Map ID", mapId);
            isdrawing = false;
            if (GUILayout.Button("Load by Map ID:"))
            {
                map = Resources.Load<MapData>(string.Format(MAPDATA_FORMAT, mapId));
                if (map == null)
                {
                    map = ScriptableObject.CreateInstance<MapData>();
                    map.packs = new List<Pack>();
                    AssetDatabase.CreateAsset(map,
                        "Assets/StrawPuzzle/Resources/" + string.Format(MAPDATA_FORMAT, mapId) + ".asset");
                    AssetDatabase.SaveAssets();
                }
            }

            return;
        }

        isdrawing = true;
        map.row = EditorGUILayout.IntField("Số hàng", map.row);
        map.col = EditorGUILayout.IntField("Số cột", map.col);
        map.coinReward = EditorGUILayout.IntField("Điểm thưởng chiến thắng", map.coinReward);
        map.difficulty = (Difficulty)EditorGUILayout.EnumPopup("Độ khó", map.difficulty);
        map.time = EditorGUILayout.IntField("Thời gian chơi", map.time);
        map.cameraZoom = EditorGUILayout.IntField("Camera zoom", map.cameraZoom);
        map.padding = EditorGUILayout.FloatField("Padding", map.padding);
        EditorGUILayout.Space();
        if (GUILayout.Button("Save"))
        {
            EditorUtility.SetDirty(map);
            AssetDatabase.SaveAssets();
        }

        if (GUILayout.Button("Save and close"))
        {
            EditorUtility.SetDirty(map);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            isdrawing = false;
            map = null;
            selectedIndex = -1;
            arraySelected = new List<int>();
        }

        if (GUILayout.Button("Reset"))
        {
            isdrawing = false;
            map = null;
            selectedIndex = -1;
            arraySelected = new List<int>();
        }
    }

    private void DrawMap()
    {
        if (isdrawing)
            for (int y = map.row - 1; y >= 0; y--)
            {
                GUILayout.BeginHorizontal();
                for (int x = 0; x < map.col; x++) // Vẽ từ trái qua phải
                {
                    int index = y * map.col + x;
                    if (GUILayout.Button(index.ToString(),
                            arraySelected.Contains(index) ? GetStyleFromColor(Color.green) : GUI.skin.button,
                            GUILayout.Width(cellSize), GUILayout.Height(cellSize)))
                    {
                        map.packs[selectedIndex].points.Add(new Point() { indexPosition = index, indexColor = 0 });
                        arraySelected.Add(index);
                    }
                }

                GUILayout.EndHorizontal();
            }
    }

    private void DrawLineData()
    {
        if (!isdrawing)
            return;
        // draw color
        GUILayout.Label("Colors:");
        GUILayout.BeginHorizontal();
        for (int i = 0; i < MapData.colors.Length; i++)
        {
            GUILayout.Label(i.ToString(), GUILayout.Width(cellSize));
        }

        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        for (int i = 0; i < MapData.colors.Length; i++)
        {
            EditorGUILayout.ColorField("", MapData.colors[i], GUILayout.Width(cellSize));
        }

        GUILayout.EndHorizontal();
        GUILayout.Space(10);
        // draw packs
        GUILayout.BeginVertical();
        for (int i = 0; i < map.packs.Count; i++)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Select",
                    selectedIndex == i ? GetStyleFromColor(Color.green) : new GUIStyle(GUI.skin.button),
                    GUILayout.Width(2 * cellSize), GUILayout.Height(cellSize)))
            {
                selectedIndex = i;
                arraySelected = new List<int>();
                arraySelected.AddRange(map.packs[selectedIndex].points.Select(x => x.indexPosition));
            }

            if (GUILayout.Button("+", GUILayout.Width(cellSize), GUILayout.Height(cellSize)))
            {
                map.packs[i].points.Add(new Data.Point());
            }

            if (GUILayout.Button("-", GUILayout.Width(cellSize), GUILayout.Height(cellSize)))
            {
                map.packs[i].points.RemoveAt(0);
            }

            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Points:", GUILayout.Width(2 * cellSize));
            for (int j = 0; j < map.packs[i].points.Count; j++)
            {
                map.packs[i].points[j].indexPosition = EditorGUILayout.IntField("",
                    map.packs[i].points[j].indexPosition, GUILayout.Width(cellSize));
            }

            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label("IndexColor:", GUILayout.Width(2 * cellSize));
            for (int j = 0; j < map.packs[i].points.Count; j++)
            {
                map.packs[i].points[j].indexColor = EditorGUILayout.IntField("", map.packs[i].points[j].indexColor,
                    GUILayout.Width(cellSize));
            }

            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
            GUILayout.EndHorizontal();
        }

        if (GUILayout.Button("Add Line", GUILayout.Width(3 * cellSize)))
        {
            map.packs.Add(new Pack());
        }

        if (GUILayout.Button("Remove Line", GUILayout.Width(3 * cellSize)))
        {
            map.packs.RemoveAt(map.packs.Count - 1);
        }

        GUILayout.EndVertical();
    }

    static GUIStyle GetStyleFromColor(Color color)
    {
        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.normal.textColor = Color.black;
        style.normal.background = MakeTex(100, 100, color);
        return style;
    }

    private static Texture2D MakeTex(int width, int height, Color color)
    {
        Texture2D tex = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];

        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = color;
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }


    [MenuItem("Function/MapEditor")]
    public static void ShowWindow()
    {
        EditorWindow.GetWindow(typeof(MapEditor));
    }
}