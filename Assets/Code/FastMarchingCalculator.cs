using NativeCollectionsExtended;
using System.Diagnostics;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;


internal class FastMarchingCalculator
{
    internal NativeArray<FMCost> FMGrid;
    internal int2 Goal;
    internal uint Version;
    LinearQueue<int> _queue;
    internal FastMarchingCalculator(int2 gridSize)
    {
        FMGrid = new NativeArray<FMCost>(gridSize.x * gridSize.y, Allocator.Persistent);
        _queue = new LinearQueue<int>(Allocator.Persistent);
        Version = 0;
        Goal = -1;
    }
    internal void Run(float3 gridStart, NativeArrayReadOnly<TileCost> costGrid, int2 gridSize, float tileSize)
    {
        if (!Input.GetMouseButton(2))
            return;

        Goal = -1;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, gridStart);
        if(plane.Raycast(ray, out float distance))
        {
            float3 intersection = ray.GetPoint(distance);
            float3 intersection_fromStart = intersection - gridStart;
            float2 intersection_fromStart_2d = new float2(intersection_fromStart.x, intersection_fromStart.z);
            Goal = (int2)math.floor(intersection_fromStart_2d / tileSize);
        }

        if(math.any(Goal < 0) | math.any(Goal >= gridSize))
            return;

        if (costGrid[Goal.y * gridSize.x + Goal.x].Equals(TileCost.UNWALKABLE))
            return;

        Version++;

        new Job
        {
            GoalTile = Goal.y * gridSize.x + Goal.x,
            GridSize = gridSize,
            CostGrid = costGrid,
            FMGrid = FMGrid,
            Queue = _queue,
        }.Run();
    }
    internal void Run(float3 gridStart, NativeArrayReadOnly<TileCost> costGrid, int2 gridSize, float tileSize, int2 goal)
    {
        Goal = goal;
        Version++;

        new Job
        {
            GoalTile = Goal.y * gridSize.x + Goal.x,
            GridSize = gridSize,
            CostGrid = costGrid,
            FMGrid = FMGrid,
            Queue = _queue,
        }.Run();
    }
    internal void Run(float3 gridStart, NativeArrayReadOnly<TileCost> costGrid, int2 gridSize, float tileSize, int2 goal, ref double elapsedTime)
    {
        Goal = goal;
        Version++;

        Stopwatch sw = new Stopwatch();
        sw.Start();
        new Job
        {
            GoalTile = Goal.y * gridSize.x + Goal.x,
            GridSize = gridSize,
            CostGrid = costGrid,
            FMGrid = FMGrid,
            Queue = _queue,
        }.Run();
        sw.Start();
        elapsedTime += sw.Elapsed.TotalMilliseconds;
    }

    [BurstCompile]
    struct Job : IJob
    {
        internal int GoalTile;
        internal int2 GridSize;
        [ReadOnly] internal NativeArrayReadOnly<TileCost> CostGrid;
        internal NativeArray<FMCost> FMGrid;
        internal LinearQueue<int> Queue;
        public void Execute()
        {
            NativeArray<FMCost> fmGrid = FMGrid;
            NativeArrayReadOnly<TileCost> costGrid = CostGrid;
            int2 gridSize = GridSize;
            int gridTileCnt = GridSize.x * GridSize.y;

            Queue.Clear();
            LinearQueue<int>.Writer queueWriter = Queue.AsWriter();

            //LOOKUP TABLE

            int idx_cur;
            int4 idx_n_e_s_w;
            bool4 overflow_n_e_s_w;
            FMCost fmcost_cur;
            FMCost fmcost_n;
            FMCost fmcost_e;
            FMCost fmcost_s;
            FMCost fmcost_w;
            float4 f_fmcost_n_e_s_w;
            bool4 inQueue_n_e_s_w;
            byte cost_cur;
            byte cost_n;
            byte cost_e;
            byte cost_s;
            byte cost_w;
            bool4 walkable_n_e_s_w;

            //RESET GRID

            for (int i = 0; i < fmGrid.Length; i++)
                fmGrid[i] = FMCost.MAX_COST__NOT_IN_QUEUE;

            //SUBMIT GOAL

            idx_cur = GoalTile;
            SetLookupTable();
            EnqueueNeighbors(fmGrid, ref queueWriter, cost_cur, 0, idx_n_e_s_w, f_fmcost_n_e_s_w, walkable_n_e_s_w, inQueue_n_e_s_w);
            FMGrid[idx_cur] = new FMCost(0, false);

            //LOOP

            while (!queueWriter.IsEmpty())
            {
                idx_cur = queueWriter.Dequeue();
                SetLookupTable();
                float minCost = FindMinCost(cost_cur, fmcost_cur.Cost, f_fmcost_n_e_s_w);
                EnqueueNeighbors(fmGrid, ref queueWriter, cost_cur, minCost, idx_n_e_s_w, f_fmcost_n_e_s_w, walkable_n_e_s_w, inQueue_n_e_s_w);
                FMGrid[idx_cur] = new FMCost(minCost, false);
            }

            void SetLookupTable()
            {
                idx_n_e_s_w = idx_cur + new int4(gridSize.x, 1, -gridSize.x, -1);

                overflow_n_e_s_w = new bool4
                {
                    x = idx_n_e_s_w.x >= gridTileCnt,
                    y = (idx_cur + 1) % gridSize.x == 0,
                    z = idx_n_e_s_w.z < 0,
                    w = idx_cur % gridSize.x == 0
                };

                fmcost_n = FMCost.MAX_COST__IN_QUEUE;
                fmcost_e = FMCost.MAX_COST__IN_QUEUE;
                fmcost_s = FMCost.MAX_COST__IN_QUEUE;
                fmcost_w = FMCost.MAX_COST__IN_QUEUE;

                cost_n = TileCost.UNWALKABLE.Val;
                cost_e = TileCost.UNWALKABLE.Val;
                cost_s = TileCost.UNWALKABLE.Val;
                cost_w = TileCost.UNWALKABLE.Val;

                fmcost_cur = fmGrid[idx_cur];
                if (!overflow_n_e_s_w.x) fmcost_n = fmGrid[idx_n_e_s_w.x];
                if (!overflow_n_e_s_w.y) fmcost_e = fmGrid[idx_n_e_s_w.y];
                if (!overflow_n_e_s_w.z) fmcost_s = fmGrid[idx_n_e_s_w.z];
                if (!overflow_n_e_s_w.w) fmcost_w = fmGrid[idx_n_e_s_w.w];

                f_fmcost_n_e_s_w = new float4(fmcost_n.Cost, fmcost_e.Cost, fmcost_s.Cost, fmcost_w.Cost);
                inQueue_n_e_s_w = new bool4(fmcost_n.InQueue, fmcost_e.InQueue, fmcost_s.InQueue, fmcost_w.InQueue);

                cost_cur = costGrid[idx_cur].Val;
                if (!overflow_n_e_s_w.x) cost_n = costGrid[idx_n_e_s_w.x].Val;
                if (!overflow_n_e_s_w.y) cost_e = costGrid[idx_n_e_s_w.y].Val;
                if (!overflow_n_e_s_w.z) cost_s = costGrid[idx_n_e_s_w.z].Val;
                if (!overflow_n_e_s_w.w) cost_w = costGrid[idx_n_e_s_w.w].Val;

                walkable_n_e_s_w = new bool4
                {
                    x = cost_n != TileCost.UNWALKABLE.Val,
                    y = cost_e != TileCost.UNWALKABLE.Val,
                    z = cost_s != TileCost.UNWALKABLE.Val,
                    w = cost_w != TileCost.UNWALKABLE.Val,
                };
            }
        }
        static float FindMinCost(byte curCost, float curFCost, float4 neighborCosts)
        {
            float curCost_f = (float)curCost;

            float minHor = math.min(neighborCosts.y, neighborCosts.w);
            float minVer = math.min(neighborCosts.x, neighborCosts.z);

            float minDif = minHor - minVer;

            if (math.abs(minDif) >= curCost_f)
                return math.min(minHor, minVer) + curCost_f;

            return (minHor + minVer + math.sqrt(2 * curCost_f * curCost_f - minDif * minDif)) * 0.5f;
        }
        static void EnqueueNeighbors(NativeArray<FMCost> fmGrid, ref LinearQueue<int>.Writer queueWriter, byte cost_cur, float curFCost, int4 idx_n_e_s_w, 
            float4 fmcost_n_e_s_w, bool4 walkable_n_e_s_w, bool4 inQueue_n_e_s_w)
        {
            float cost_cur_f = (float)cost_cur;

            if (!inQueue_n_e_s_w.x & walkable_n_e_s_w.x & fmcost_n_e_s_w.x > curFCost + cost_cur_f)
            {
                fmGrid[idx_n_e_s_w.x] = new FMCost(fmcost_n_e_s_w.x, true);
                queueWriter.Enqueue(idx_n_e_s_w.x);
            }
            if (!inQueue_n_e_s_w.y & walkable_n_e_s_w.y & fmcost_n_e_s_w.y > curFCost + cost_cur_f)
            {
                fmGrid[idx_n_e_s_w.y] = new FMCost(fmcost_n_e_s_w.y, true);
                queueWriter.Enqueue(idx_n_e_s_w.y);
            }
            if (!inQueue_n_e_s_w.z & walkable_n_e_s_w.z & fmcost_n_e_s_w.z > curFCost + cost_cur_f)
            {
                fmGrid[idx_n_e_s_w.z] = new FMCost(fmcost_n_e_s_w.z, true);
                queueWriter.Enqueue(idx_n_e_s_w.z);
            }
            if (!inQueue_n_e_s_w.w & walkable_n_e_s_w.w & fmcost_n_e_s_w.w > curFCost + cost_cur_f)
            {
                fmGrid[idx_n_e_s_w.w] = new FMCost(fmcost_n_e_s_w.w, true);
                queueWriter.Enqueue(idx_n_e_s_w.w);
            }
        }
    }
}
internal struct FMCost
{
    internal static readonly FMCost MAX_COST__IN_QUEUE = new FMCost { _data = math.asuint(float.MaxValue) | IN_QUEUE };
    internal static readonly FMCost MAX_COST__NOT_IN_QUEUE = new FMCost { _data = math.asuint(float.MaxValue) & ~IN_QUEUE };
    internal const uint IN_QUEUE = 0x80000000;
    uint _data;
    internal FMCost(float cost, bool inQueue)
    {
        _data = math.asuint(cost);
        _data |= inQueue ? IN_QUEUE : 0;
    }
    internal float Cost => math.asfloat(_data & ~IN_QUEUE);
    internal bool InQueue
    {
        get => (_data & IN_QUEUE) != 0;
    }
    internal static FMCost MarkInQueue(FMCost fmcost)
    {
        fmcost._data |= IN_QUEUE;
        return fmcost;
    }
    public float GetDistance() => Cost;
}