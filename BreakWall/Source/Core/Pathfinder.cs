using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace BreakWall.Source.Core
{
    public static class Pathfinder
    {
        public static List<Point> FindPath(Point start, Point goal, bool[,] occupied, int width, int height)
        {
            // Временно "освобождаем" стартовую клетку, чтобы BFS мог начать
            bool startWasOccupied = occupied[start.X, start.Y];
            occupied[start.X, start.Y] = false;

            var queue = new Queue<Point>();
            var cameFrom = new Dictionary<Point, Point>();
            var visited = new bool[width, height];

            queue.Enqueue(start);
            visited[start.X, start.Y] = true;

            Point[] directions = { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) };
            bool found = false;

            while (queue.Count > 0 && !found)
            {
                Point current = queue.Dequeue();

                if (current == goal)
                {
                    found = true;
                    break;
                }

                foreach (var dir in directions)
                {
                    Point next = new Point(current.X + dir.X, current.Y + dir.Y);
                    if (next.X < 0 || next.X >= width || next.Y < 0 || next.Y >= height) continue;
                    if (visited[next.X, next.Y]) continue;
                    if (occupied[next.X, next.Y]) continue;

                    visited[next.X, next.Y] = true;
                    cameFrom[next] = current;
                    queue.Enqueue(next);
                }
            }

            // Восстанавливаем занятость стартовой клетки
            occupied[start.X, start.Y] = startWasOccupied;

            if (found)
            {
                return ReconstructPath(cameFrom, start, goal);
            }

            // Путь не найден — идём к ближайшей стене
            return FindPathToNearestWall(start, occupied, width, height);
        }

        private static List<Point> ReconstructPath(Dictionary<Point, Point> cameFrom, Point start, Point goal)
        {
            var path = new List<Point>();
            Point current = goal;
            while (current != start)
            {
                path.Add(current);
                current = cameFrom[current];
            }
            path.Reverse();
            return path;
        }

        private static List<Point> FindPathToNearestWall(Point start, bool[,] occupied, int width, int height)
        {
            var queue = new Queue<Point>();
            var cameFrom = new Dictionary<Point, Point>();
            var visited = new bool[width, height];

            queue.Enqueue(start);
            visited[start.X, start.Y] = true;

            Point[] directions = { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) };

            while (queue.Count > 0)
            {
                Point current = queue.Dequeue();

                // Нашли стену (занятую клетку), но не стартовую
                if (occupied[current.X, current.Y] && current != start)
                {
                    var path = new List<Point>();
                    Point c = current;
                    while (c != start)
                    {
                        path.Add(c);
                        c = cameFrom[c];
                    }
                    path.Reverse();
                    return path;
                }

                foreach (var dir in directions)
                {
                    Point next = new Point(current.X + dir.X, current.Y + dir.Y);
                    if (next.X < 0 || next.X >= width || next.Y < 0 || next.Y >= height) continue;
                    if (visited[next.X, next.Y]) continue;
                    if (occupied[next.X, next.Y]) continue; // стены не проходим

                    visited[next.X, next.Y] = true;
                    cameFrom[next] = current;
                    queue.Enqueue(next);
                }
            }

            return new List<Point>();
        }
    }
}