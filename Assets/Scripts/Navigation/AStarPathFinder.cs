using System.Collections.Generic;
using UnityEngine;

public static class AStarPathFinder
{
    private const int StraightMoveCost = 10;
    private const int DiagonalMoveCost = 14;

    private static readonly Vector2Int[] Directions =
    {
        new(-1, 0),
        new(1, 0),
        new(0, -1),
        new(0, 1),
        new(-1, -1),
        new(-1, 1),
        new(1, -1),
        new(1, 1)
    };

    public static List<Vector2Int> FindPath(bool[,] grid, Vector2Int start, Vector2Int end)
    {
        if (grid == null || grid.Length == 0
            || !IsInBounds(grid, start) || !IsInBounds(grid, end)
            || !grid[start.x, start.y] || !grid[end.x, end.y])
        {
            return null;
        }

        int columns = grid.GetLength(0);
        int rows = grid.GetLength(1);
        Vector2Int[,] parents = new Vector2Int[columns, rows];
        int[,] gCosts = new int[columns, rows];
        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                gCosts[x, y] = int.MaxValue;
            }
        }

        gCosts[start.x, start.y] = 0;
        List<Vector2Int> openSet = new() { start };
        HashSet<Vector2Int> closedSet = new();

        while (openSet.Count > 0)
        {
            int bestIndex = 0;
            Vector2Int current = openSet[0];
            int bestHeuristic = GetHeuristic(current, end);
            int bestFCost = gCosts[current.x, current.y] + bestHeuristic;

            for (int i = 1; i < openSet.Count; i++)
            {
                Vector2Int candidate = openSet[i];
                int heuristic = GetHeuristic(candidate, end);
                int fCost = gCosts[candidate.x, candidate.y] + heuristic;
                if (fCost < bestFCost || (fCost == bestFCost && heuristic < bestHeuristic))
                {
                    bestIndex = i;
                    current = candidate;
                    bestHeuristic = heuristic;
                    bestFCost = fCost;
                }
            }

            openSet.RemoveAt(bestIndex);
            if (current == end)
            {
                return RetracePath(start, end, parents);
            }

            closedSet.Add(current);
            foreach (Vector2Int direction in Directions)
            {
                Vector2Int neighbor = current + direction;
                if (!IsInBounds(grid, neighbor) || !grid[neighbor.x, neighbor.y] || closedSet.Contains(neighbor))
                {
                    continue;
                }

                bool isDiagonal = direction.x != 0 && direction.y != 0;
                if (isDiagonal && (!grid[current.x + direction.x, current.y]
                    || !grid[current.x, current.y + direction.y]))
                {
                    continue;
                }

                int moveCost = isDiagonal ? DiagonalMoveCost : StraightMoveCost;
                int tentativeGCost = gCosts[current.x, current.y] + moveCost;
                if (tentativeGCost >= gCosts[neighbor.x, neighbor.y])
                {
                    continue;
                }

                gCosts[neighbor.x, neighbor.y] = tentativeGCost;
                parents[neighbor.x, neighbor.y] = current;
                if (!openSet.Contains(neighbor))
                {
                    openSet.Add(neighbor);
                }
            }
        }

        return null;
    }

    private static List<Vector2Int> RetracePath(Vector2Int start, Vector2Int end, Vector2Int[,] parents)
    {
        List<Vector2Int> path = new();
        Vector2Int current = end;
        while (current != start)
        {
            path.Add(current);
            current = parents[current.x, current.y];
        }

        path.Reverse();
        return path;
    }

    private static int GetHeuristic(Vector2Int from, Vector2Int to)
    {
        int dx = Mathf.Abs(from.x - to.x);
        int dy = Mathf.Abs(from.y - to.y);
        int diagonalSteps = Mathf.Min(dx, dy);
        int straightSteps = Mathf.Max(dx, dy) - diagonalSteps;
        return diagonalSteps * DiagonalMoveCost + straightSteps * StraightMoveCost;
    }

    private static bool IsInBounds(bool[,] grid, Vector2Int index)
    {
        return index.x >= 0 && index.x < grid.GetLength(0)
            && index.y >= 0 && index.y < grid.GetLength(1);
    }
}
