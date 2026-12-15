using NativeCollectionsExtended;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

internal class DijkstraCalculator
{
    internal NativeArray<DijkstraCost> DCosts;
    internal NativeFloatHeap<int> Heap;
    internal uint Version;
    internal int2 Goal;
    internal DijkstraCalculator(int2 gridSize)
    {
        DCosts = new NativeArray<DijkstraCost>(gridSize.x * gridSize.y, Allocator.Persistent);
        Heap = new NativeFloatHeap<int>(1, Allocator.Persistent);
        Version = 0;
        Goal = -1;
    }
    internal void Run(float3 gridStart, float tileSize, int2 gridSize, NativeArrayReadOnly<TileCost> costs)
    {
        if (!Input.GetMouseButton(2))
            return;

        Goal = -1;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, gridStart);
        if (plane.Raycast(ray, out float distance))
        {
            float3 intersection = ray.GetPoint(distance);
            float3 intersection_fromStart = intersection - gridStart;
            float2 intersection_fromStart_2d = new float2(intersection_fromStart.x, intersection_fromStart.z);
            Goal = (int2)math.floor(intersection_fromStart_2d / tileSize);
        }

        if (math.any(Goal < 0) | math.any(Goal >= gridSize))
            return;

        if (costs[Goal.y * gridSize.x + Goal.x].Equals(TileCost.UNWALKABLE))
            return;

        Version++;

        new Job
        {
            DCosts = DCosts,
            GridSize = gridSize,
            Costs = costs,
            GoalTile = Goal,
            Heap = Heap,
        }.Run();
    }
    internal void Run(float3 gridStart, float tileSize, int2 gridSize, NativeArrayReadOnly<TileCost> costs, int2 goal)
    {
        Goal = goal;

        Version++;

        new Job
        {
            DCosts = DCosts,
            GridSize = gridSize,
            Costs = costs,
            GoalTile = Goal,
            Heap = Heap,
        }.Run();
    }
    internal void Run(float3 gridStart, float tileSize, int2 gridSize, NativeArrayReadOnly<TileCost> costs, int2 goal, ref double elapsedTime)
    {
        Goal = goal;

        Version++;
        Stopwatch sw = new Stopwatch();
        sw.Start();
        new Job
        {
            DCosts = DCosts,
            GridSize = gridSize,
            Costs = costs,
            GoalTile = Goal,
            Heap = Heap,
        }.Run();
        sw.Stop();
        elapsedTime += sw.Elapsed.TotalMilliseconds;
    }
    [BurstCompile]
    struct Job : IJob
    {
        private const float DIAGONAL_COST = 1.41f;
        internal int2 GridSize;
        internal int2 GoalTile;
        [ReadOnly] internal NativeArrayReadOnly<TileCost> Costs;
        internal NativeArray<DijkstraCost> DCosts;
        internal NativeFloatHeap<int> Heap;

        public void Execute()
        {
            int gridLength = GridSize.x * GridSize.y;

            Heap.Clear();

            for (int i = 0; i < gridLength; i++)
            {
                DCosts[i] = new DijkstraCost
                {
                    Cost = float.MaxValue,
                    State = DijkstraState.Normal
                };
            }

            if (math.any(GoalTile < 0) || math.any(GoalTile >= GridSize))
                return;

            int goalIndex = GoalTile.x + GoalTile.y * GridSize.x;

            if (Costs[goalIndex].Val == 0)
                return;

            DCosts[goalIndex] = new DijkstraCost
            {
                Cost = 0f,
                State = DijkstraState.InQueue
            };

            Heap.Add(goalIndex, 0f);

            while (!Heap.IsEmpty)
            {
                int currentIndex = Heap.ExtractMin();

                DijkstraCost current = DCosts[currentIndex];

                if (current.State == DijkstraState.Done)
                    continue;

                current.State = DijkstraState.Done;
                DCosts[currentIndex] = current;

                int2 currentTile = new int2(
                    currentIndex % GridSize.x,
                    currentIndex / GridSize.x
                );

                // Visit all 8 neighbors.
                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        if (x == 0 && y == 0)
                            continue;

                        int2 offset = new int2(x, y);
                        int2 neighborTile = currentTile + offset;

                        if (math.any(neighborTile < 0) ||
                            math.any(neighborTile >= GridSize))
                            continue;

                        int neighborIndex =
                            neighborTile.x + neighborTile.y * GridSize.x;

                        TileCost neighborCost = Costs[neighborIndex];

                        if (neighborCost.Val == 0)
                            continue;

                        // Prevent diagonal corner cutting.
                        bool diagonal = x != 0 && y != 0;

                        if (diagonal)
                        {
                            int2 sideTileA = currentTile + new int2(x, 0);
                            int2 sideTileB = currentTile + new int2(0, y);

                            int sideIndexA =
                                sideTileA.x + sideTileA.y * GridSize.x;

                            int sideIndexB =
                                sideTileB.x + sideTileB.y * GridSize.x;

                            if (Costs[sideIndexA].Val == 0 ||
                                Costs[sideIndexB].Val == 0)
                                continue;
                        }

                        DijkstraCost neighbor = DCosts[neighborIndex];

                        if (neighbor.State == DijkstraState.Done)
                            continue;

                        float movementCost = diagonal
                            ? DIAGONAL_COST
                            : 1f;

                        float newCost = current.Cost +
                            movementCost * neighborCost.Val;

                        if (newCost >= neighbor.Cost)
                            continue;

                        neighbor.Cost = newCost;
                        neighbor.State = DijkstraState.InQueue;

                        DCosts[neighborIndex] = neighbor;

                        // Duplicate entries are intentional.
                        Heap.Add(neighborIndex, newCost);
                    }
                }
            }
        }
    }
}

internal struct DijkstraCost
{
    internal float Cost;
    internal DijkstraState State;
}
internal enum DijkstraState
{
    Normal,
    InQueue,
    Done,
}