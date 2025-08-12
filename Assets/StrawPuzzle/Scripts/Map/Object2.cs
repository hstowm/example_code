using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace StrawPuzzle.Line2
{
    public class Point
    {
        public Vector2 Position => position;
        public int RelativeIndex => indexMap;
        public Color Color => color;
        public Point Next => _next;
        public Point Prev => _prev;
        public Object2 Parent => parent;

        [SerializeField] private int indexMap;
        [SerializeField] private Vector2 position;
        [SerializeField] private Color color;
        private Object2 parent;
        private Point _next;
        private Point _prev;

        //private int[] availableIndexes = new int[5];


        public Point(int indexMap, Color color)
        {
            this.indexMap = indexMap;
            this.color = color;
            this.position = MapController.GetPositionAt(indexMap);
        }

        public void SetParent(Object2 parent)
        {
            this.parent = parent;
        }

        public void SetNext(Point next)
        {
            _next = next;
            next._prev = this;
        }

        public void SetPrev(Point prev)
        {
            _prev = prev;
            prev._next = this;
        }

        public void SetPosition(Vector2 position)
        {
            this.position = position;
        }

        public void LerpPrev(float percent)
        {
            if (Prev == null)
                return;
            position = Vector3.LerpUnclamped(RelativePosition, Prev.RelativePosition, percent);
        }

        public void LerpNext(float percent)
        {
            if (Next == null)
                return;
            position = Vector3.LerpUnclamped(RelativePosition, Next.RelativePosition, percent);
        }

        public Vector2 RelativePosition => MapController.GetPositionAt(indexMap);

        public void UpdateData()
        {
            indexMap = MapController.GetRelativeIndex(position);
        }

        public void SetRelativeIndex(int index)
        {
            this.indexMap = index;
        }

        public void ResetPosition()
        {
            position = MapController.GetPositionAt(indexMap);
        }

        public void Destroy()
        {
            parent.Destroy(this);
        }
    }

    public class Object2
    {
        public List<Point> currentPoints = new List<Point>();
        private int _col => MapController.MapData.col;
        private int _row => MapController.MapData.row;

        private int i, j;
        private Point p0, p1, p2, p3, pnew, mousePoint;
        private float t, cellsize, currentValueGradial;
        private Vector2 newPoint, mousePosition;

        private Vector2 mp0, mp1, mp2, mp3, mp4, mp5;
        private int mouseIndex;
        private float dmp0 = 0.1f;
        private int dmp1 = 0;
        private int findLastIndex = -1;
        private int indexPoint;
        int indexMap1, indexMap2;
        Vector2Int A, B, C, dir, right, left;

        public Object2()
        {
            renderer = new LineRendererDrawing();
        }

        public void Update()
        {
            DrawSmoothLine();
        }

        public void OnDrag()
        {
#if UNITY_EDITOR
            mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
#else
            mousePosition = Camera.main.ScreenToWorldPoint(Input.touches[0].position);
#endif
            /// Vẫn bị conflict phần select và drag. 
            /// cách giải quyết là tách đôi code xử lý o'n drag và onmoveobject riêng.

            if (currentPoints.Count == 0)
            {
                Debug.Log(0);
                return;
            }

            // if (MapController.OutOfMap(mousePosition))
            // {
            //     Debug.Log(1);
            //     return;
            // }

            if (currentPoints.Count == 1)
            {
                if (CheckNextPoint(mousePosition) != 0)
                {
                    return;
                }

                currentPoints[0].SetPosition(mousePosition);
                currentPoints[0].UpdateData();
                Debug.Log(2);
                return;
            }

            mp5 = mousePosition;
            mp4 = Vector2.MoveTowards(currentPoints.First().Position, mp5,5 * Time.deltaTime);
            mp1 = mp4 - currentPoints[1].RelativePosition;
            mp3 = mp4 - currentPoints[0].RelativePosition; // khoang cách từ điềm đầu đến điểm di chuyển
            mp0 = Mathf.Abs(mp3.x) > Mathf.Abs(mp3.y) ? mp3 * Vector2.right : mp3 * Vector2.up;
            mp2 = currentPoints[1].RelativePosition - currentPoints[0].RelativePosition; // khoảng cách giữa 2 ô??
            /// xas dinh lui hay tien
            mouseIndex = MapController.GetRelativeIndex(mousePosition);
            t = Vector2.Dot(mp3.normalized, mp2.normalized);
            Debug.Log("t: " + (t > 0));
            dmp1 = mp1.magnitude < mp2.magnitude && t > 0 &&
                   currentPoints.Find(x => x.RelativeIndex == mouseIndex) != null
                ? -1
                : 1; // -1: lùi, 1 tiến
            if (dmp1 == 1)
            {
                path = MapController.PathFinding(currentPoints[0].RelativeIndex,
                    MapController.GetRelativeIndex(mousePosition));
                indexPath = 0;

                if (path != null && path.Count > 0 && indexPath < path.Count)
                {
                    C = new Vector2Int(path[indexPath].x, path[indexPath].y);
                    mp5 = MapController.GetPositionAt(C.y * _row + C.x);
                    mp4 = Vector2.MoveTowards(currentPoints.First().Position, mp5, 7 * Time.deltaTime);
                }
            }

            if (CheckNextPoint(mp4) != 0)
            {
                return;
            }

            MoveObject();
        }

        List<Vector2Int> path = new List<Vector2Int>();
        int indexPath = 0;

        public void OnMoveObject(Vector2 targetPosition)
        {
            if (currentPoints.Count == 0)
            {
                Debug.Log(0);
                return;
            }

            if (MapController.OutOfMap(targetPosition))
            {
                Debug.Log(1);
                return;
            }

            if (path == null || path.Count == 0) // đã đi hết điểm cũ
            {
                path = MapController.PathFinding(currentPoints[0].RelativeIndex,
                    MapController.GetRelativeIndex(targetPosition));
                indexPath = 0;
                Debug.Log(3);
            }


            if (path == null || path.Count == 0 || indexPath >= path.Count)
            {
                path = null;
                indexPath = 0;
                Debug.Log(4);
                ResetPosition();

                return;
            }
            else
            {
                C = new Vector2Int(path[indexPath].x, path[indexPath].y);
                mp5 = MapController.GetPositionAt(C.y * _row + C.x);
                Debug.Log(5);
            }

            mp4 = Vector2.MoveTowards(currentPoints.First().Position, mp5, 5 * Time.deltaTime);
            j = CheckNextPoint(mp4);
            if (j != 0)
            {
                path = null;
                ResetPosition();

                MapController.instance.position = currentPoints.First().Position;

                indexPath = 0;
                Debug.Log(6);
                Debug.LogError("Lỗi điều hướng: " + j);
                return;
            }

            if (currentPoints.Count == 1)
            {
                needUpdate = Vector3.Distance(currentPoints[0].Position,
                    MapController.GetPositionAt(MapController.GetIndexFromInt(path[indexPath]))) < 0.3f;
                currentPoints[0].SetPosition(mp4);
                if (needUpdate)
                {
                    currentPoints[0].UpdateData();
                    indexPath++;
                }

                Debug.Log(2);
                return;
            }


            mp1 = mp4 - currentPoints[1].RelativePosition;
            mp3 = mp4 - currentPoints[0].RelativePosition; // khoang cách từ điềm đầu đến điểm di chuyển
            mp0 = Mathf.Abs(mp3.x) > Mathf.Abs(mp3.y) ? mp3 * Vector2.right : mp3 * Vector2.up;
            mp2 = currentPoints[0].RelativePosition - currentPoints[1].RelativePosition; // khoảng cách giữa 2 ô??
            /// xas dinh lui hay tien
            dmp1 = 1;
            MoveObject();
        }

        private void MoveObject()
        {
            needUpdate =
                mp0.magnitude > mp2.magnitude / 1.2f;


            if (dmp1 > 0) // tien len
            {
                indexPoint = MapController.GetRelativeIndex(mp4);
                if (MapController.GetPointAt(indexPoint, currentPoints[0]) != null)
                {
                    return;
                }

                currentPoints[0].SetPosition(mp4);
                for (i = 1; i < currentPoints.Count; i++)
                {
                    currentPoints[i]
                        .LerpPrev(mp0.magnitude /
                                  mp2.magnitude);
                }

                Debug.Log(7);
            }
            else // lui xuong
            {
                findLastIndex = FindThirdIndex(currentPoints.Last().Prev.RelativeIndex,
                    currentPoints.Last().RelativeIndex);
                if (findLastIndex == -1)
                {
                    Debug.Log(9);
                    return;
                }

                mousePoint = MapController.GetPointAt(findLastIndex, currentPoints.First());
                if (mousePoint != null)
                {
                    Debug.Log(10);
                    return;
                }

                currentPoints[0].SetPosition(mp4);
                for (i = 1; i < currentPoints.Count - 1; i++)
                {
                    currentPoints[i].LerpNext(mp0.magnitude / mp2.magnitude);
                }

                currentPoints.Last().SetPosition(Vector3.Lerp(currentPoints.Last().RelativePosition,
                    MapController.GetPositionAt(findLastIndex), mp0.magnitude / mp2.magnitude));
                Debug.Log(8);
            }

            if (needUpdate)
            {
                for (i = 0; i < currentPoints.Count; i++)
                {
                    currentPoints[i].UpdateData();
                }

                indexPath++;
            }
        }

        bool needUpdate = false;
        private Vector2Int head, target, delta;

        private readonly Vector2Int[] directions = new Vector2Int[]
        {
            new Vector2Int(0, 1), // lên
            new Vector2Int(1, 0), // phải
            new Vector2Int(0, -1), // xuống
            new Vector2Int(-1, 0), // trái
            Vector2Int.zero,
        };

        private int CheckNextPoint(Vector2 position)
        {
            if (MapController.OutOfMap(position))
            {
                return 1;
            }

            mouseIndex = MapController.GetRelativeIndex(position);
            if (mouseIndex == -1)
            {
                return 1;
            }


            target = MapController.GetPositionIntAt(mouseIndex);
            head = MapController.GetPositionIntAt(currentPoints.First().RelativeIndex);
            delta = target - head;
            if (!directions.Contains(delta))
            {
                return 4;
            }

            mousePoint = MapController.GetPointAt(mouseIndex, currentPoints.First());
            destroyedPoints.Clear();
            if (mousePoint != null)
            {
                if (mousePoint.Parent != this)
                {
                    if (mousePoint.Color == currentPoints.First().Color)
                    {
                        destroyedPoints.Add(currentPoints.First());
                        destroyedPoints.Add(mousePoint);
                        mouseIndex = mousePoint.Parent.currentPoints.IndexOf(mousePoint);
                        for (i = 1; i < currentPoints.Count; i++)
                        {
                            if (mouseIndex + i >= mousePoint.Parent.currentPoints.Count)
                            {
                                break;
                            }

                            if (currentPoints[i].Color == mousePoint.Color &&
                                mousePoint.Parent.currentPoints[mouseIndex + i].Color == mousePoint.Color)
                            {
                                destroyedPoints.Add(currentPoints[i]);
                                destroyedPoints.Add(mousePoint.Parent.currentPoints[mouseIndex + i]);
                            }
                            else
                            {
                                break;
                            }
                        }

                        for (j = i; j < currentPoints.Count; j++)
                        {
                            n = mouseIndex - (j - i + 1);
                            if (n < 0)
                            {
                                break;
                            }

                            if (currentPoints[j].Color == mousePoint.Color &&
                                mousePoint.Parent.currentPoints[n].Color == mousePoint.Color)
                            {
                                destroyedPoints.Add(currentPoints[j]);
                                destroyedPoints.Add(mousePoint.Parent.currentPoints[n]);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }

                    foreach (var point in destroyedPoints)
                    {
                        point.Destroy();
                        GameEvent.TriggerGameEvent(GameEventType.Score);
                    }

                    if (destroyedPoints.Count > 0)
                    {
                        SetExplosion.AddExplosion(destroyedPoints[0].Color, destroyedPoints[0].Position);
                    }

                    return 2;
                }
                else if (mousePoint != currentPoints.First() && mousePoint != currentPoints[1])
                {
                    return 3;
                }
            }

            return 0;
        }

        List<Point> destroyedPoints = new List<Point>();
        private int n = 0;

        public void OnEndDrag()
        {
            if (path != null && path.Count > 0)
            {
                return;
            }

            ResetPosition();
        }

        private void ResetPosition()
        {
            for (i = 0; i < currentPoints.Count; i++)
            {
                currentPoints[i].ResetPosition();
                // if (i == 0) continue;
                // target = MapController.GetPositionIntAt(currentPoints[i].RelativeIndex);
                // head = MapController.GetPositionIntAt(currentPoints[i].Prev.RelativeIndex);
                // delta = target - head;
                // if (!directions.Contains(delta)) // có trạng thai sai ô, can sua lai
                // {
                //     currentPoints[i].SetPosition(MapController.GetPositionAt(
                //         FindThirdIndex(currentPoints[i].RelativeIndex, currentPoints[i].Prev.RelativeIndex)));
                // }
            }
        }

        int FindThirdIndex(int aIndex, int bIndex)
        {
            A = new Vector2Int(aIndex % _col, aIndex / _row);
            B = new Vector2Int(bIndex % _col, bIndex / _row);
            dir = B - A;

            C = B + dir;
            if (MapController.IsInMap(C) && MapController.GetPointAt(MapController.GetIndexFromInt(C), null) == null)
                return C.y * _col + C.x;

            // Rẽ trái: (-y, x)
            left = new Vector2Int(-dir.y, dir.x);
            C = B + left;
            if (MapController.IsInMap(C) && MapController.GetPointAt(MapController.GetIndexFromInt(C), null) == null)
                return C.y * _col + C.x;

            // Rẽ phải: (y, -x)
            right = new Vector2Int(dir.y, -dir.x);
            C = B + right;
            if (MapController.IsInMap(C) && MapController.GetPointAt(MapController.GetIndexFromInt(C), null) == null)
                return C.y * _col + C.x;

            return -1; // Không có hướng nào hợp lệ
        }

        public void DrawSmoothLine()
        {
            renderer.DrawSmoothLine(currentPoints);
        }

        public void AddPoint(int indexMap, Color color)
        {
            pnew = new Point(indexMap, color);
            pnew.SetParent(this);
            if (currentPoints.Count != 0)
            {
                currentPoints.Last().SetNext(pnew);
            }

            currentPoints.Add(pnew);
        }

        public void SetColorGradient()
        {
            if (currentPoints == null || currentPoints.Count == 0 || renderer == null)
                return;
            renderer?.UpdateColor(currentPoints.Select(x => x.Color).ToArray());
        }

        public void Destroy(Point point)
        {
            indexPoint = currentPoints.IndexOf(point);
            if (indexPoint == 0) // đầu tiên thì xoá luôn, ko di cần dồn 
            {
                currentPoints.RemoveAt(0);
            }
            else
            {
                indexMap1 = currentPoints[indexPoint].RelativeIndex;
                indexMap2 = currentPoints[indexPoint].RelativeIndex;
                for (i = indexPoint + 1; i < currentPoints.Count; i++)
                {
                    indexMap1 = currentPoints[i].RelativeIndex;
                    currentPoints[i].SetRelativeIndex(indexMap2);
                    currentPoints[i].ResetPosition();
                    indexMap2 = indexMap1;
                }

                if (indexPoint - 1 >= 0 && indexPoint + 1 < currentPoints.Count)
                {
                    currentPoints[indexPoint - 1].SetNext(currentPoints[indexPoint + 1]);
                    currentPoints[indexPoint + 1].SetPrev(currentPoints[indexPoint - 1]);
                }

                currentPoints.RemoveAt(indexPoint);
            }

            SetColorGradient();
        }

        public void DestroyRender()
        {
            renderer.DestroyObjects();
        }

        private IObjectRender renderer;
    }
}