using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PathFinder
{
    public class Node
    {
        public Vector2Int Position;
        public int GCost, HCost;
        public int FCost => GCost + HCost;
        public Node Parent;
        public bool Walkable;

        public Node(Vector2Int pos, bool walkable)
        {
            Position = pos;
            Walkable = walkable;
            GCost = int.MaxValue;
        }
    }

    private int width, height;
    private Node[,] grid;

    private readonly Vector2Int[] directions = new Vector2Int[]
    {
        new Vector2Int(0, 1), // lên
        new Vector2Int(1, 0), // phải
        new Vector2Int(0, -1), // xuống
        new Vector2Int(-1, 0) // trái
    };

    public PathFinder(int width, int height)
    {
        this.width = width;
        this.height = height;
        grid = new Node[width, height];

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            Vector2Int pos = new Vector2Int(x, y);
            grid[x, y] = new Node(pos, true);
        }
    }

    public void AddBlocked(Vector2Int point)
    {
        grid[point.x, point.y].Walkable = false;
    }

    private float lastime = 0;
    
    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int end)
    {
        lastime = Time.unscaledTime;
        if (!InBounds(start) || !InBounds(end)) return null;
        Node startNode = grid[start.x, start.y];
        Node endNode = grid[end.x, end.y];
        if (!endNode.Walkable) return null;

        var openList = new List<Node> { startNode };
        var closedSet = new HashSet<Node>();
        startNode.GCost = 0;
        startNode.HCost = GetHeuristic(start, end);

        while (openList.Count > 0)
        {
            Node current = openList.OrderBy(n => n.FCost).ThenBy(n => n.HCost).First();

            if (current == endNode) return ReconstructPath(startNode, endNode);

            openList.Remove(current);
            closedSet.Add(current);

            foreach (var dir in directions)
            {
                Vector2Int neighborPos = current.Position + dir;
                if (!InBounds(neighborPos)) continue;
                Node neighbor = grid[neighborPos.x, neighborPos.y];

                if (!neighbor.Walkable || closedSet.Contains(neighbor)) 
                    continue;

                int tentativeG = current.GCost + 10;
                if (tentativeG < neighbor.GCost)
                {
                    neighbor.GCost = tentativeG;
                    neighbor.HCost = GetHeuristic(neighborPos, end);
                    neighbor.Parent = current;
                    if (!openList.Contains(neighbor)) openList.Add(neighbor);
                }
            }
        }

        return null;
    }

    private int GetHeuristic(Vector2Int a, Vector2Int b)
    {
        return 10 * (Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y)); // Manhattan
    }

    private bool InBounds(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
    }

    private List<Vector2Int> ReconstructPath(Node start, Node end)
    {
        List<Vector2Int> path = new();
        Node current = end;
        while (current != start)
        {
            path.Add(current.Position);
            current = current.Parent;
        }

        //path.Add(start.Position);
        path.Reverse();
        Debug.Log("Tổng thời gian tìm đừường: " +(Time.unscaledTime - lastime));;
        return path;
    }
}