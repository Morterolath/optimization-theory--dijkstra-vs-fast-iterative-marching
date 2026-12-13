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
using static UnityEngine.Rendering.VolumeComponent;

internal class FlowFieldCalculator
{
    internal NativeArray<float2> FlowField;
    internal uint Version;
    uint _lastUpdatedFMVersion;
    uint _lastUpdatedDjkVersion;
    internal FlowFieldCalculator(int2 gridSize)
    {
        FlowField = new NativeArray<float2>(gridSize.x * gridSize.y, Allocator.Persistent);
        Version = 0;
        _lastUpdatedFMVersion = 0;
        _lastUpdatedDjkVersion = 0;
    }
    internal void CalculateFromFastMarching(NativeArrayReadOnly<FMCost> fmGrid, uint fmVersion, int2 gridSize)
    {
        if (_lastUpdatedFMVersion == fmVersion)
            return;

        _lastUpdatedFMVersion = fmVersion;

        Version++;

        new Job_FM
        {
            FlowField = FlowField,
            GridSize = gridSize,
            FMGrid = fmGrid,
        }.Schedule(FlowField.Length, 64, default).Complete();
    }
    internal void CalculateFromDijkstra(NativeArrayReadOnly<DijkstraCost> djkGrid, uint djkVersion, int2 gridSize)
    {
        if (_lastUpdatedDjkVersion == djkVersion)
            return;

        _lastUpdatedDjkVersion = djkVersion;

        Version++;

        new Job_Djk
        {
            FlowField = FlowField,
            GridSize = gridSize,
            DGrid = djkGrid,
        }.Schedule(FlowField.Length, 64, default).Complete();
    }
    internal void CalculateFromFastMarching(NativeArrayReadOnly<FMCost> fmGrid, uint fmVersion, int2 gridSize, ref double elapsedTime)
    {
        Version++;

        Stopwatch sw = new Stopwatch();
        sw.Start();
        new Job_FM
        {
            FlowField = FlowField,
            GridSize = gridSize,
            FMGrid = fmGrid,
        }.Schedule(FlowField.Length, 64, default).Complete();
        sw.Stop();
        elapsedTime += sw.Elapsed.TotalMilliseconds;
    }
    internal void CalculateFromDijkstra(NativeArrayReadOnly<DijkstraCost> djkGrid, uint djkVersion, int2 gridSize, ref double elapsedTime)
    {
        Version++;

        Stopwatch sw = new Stopwatch();
        sw.Start();
        new Job_Djk
        {
            FlowField = FlowField,
            GridSize = gridSize,
            DGrid = djkGrid,
        }.Schedule(FlowField.Length, 64, default).Complete();
        sw.Stop();
        elapsedTime += sw.Elapsed.TotalMilliseconds;
    }

    [BurstCompile]
    struct Job_FM : IJobParallelFor
    {
        internal int2 GridSize;
        [ReadOnly] internal NativeArrayReadOnly<FMCost> FMGrid;
        internal NativeArray<float2> FlowField;
        public void Execute(int index)
        {
            int gridTileCnt = GridSize.x * GridSize.y;

            int4 idx_n_e_s_w = index + new int4(GridSize.x, 1, -GridSize.x, -1);
            bool4 overflow_n_e_s_w = new bool4
            {
                x = idx_n_e_s_w.x >= gridTileCnt,
                y = (index + 1) % GridSize.x == 0,
                z = idx_n_e_s_w.z < 0,
                w = index % GridSize.x == 0
            };

            float fcost_cur = FMGrid[index].Cost;
            float4 fcost_n_e_s_w = float.MaxValue;

            if (!overflow_n_e_s_w.x) fcost_n_e_s_w.x = FMGrid[idx_n_e_s_w.x].Cost;
            if (!overflow_n_e_s_w.y) fcost_n_e_s_w.y = FMGrid[idx_n_e_s_w.y].Cost;
            if (!overflow_n_e_s_w.z) fcost_n_e_s_w.z = FMGrid[idx_n_e_s_w.z].Cost;
            if (!overflow_n_e_s_w.w) fcost_n_e_s_w.w = FMGrid[idx_n_e_s_w.w].Cost;

            //IMPLEMENTATION 1
            /*
            float dx = fcost_n_e_s_w.y - fcost_n_e_s_w.w;
            float dy = fcost_n_e_s_w.x - fcost_n_e_s_w.z;
            return math.normalizesafe(new float2(-dx, -dy));*/

            //IMPLEMENTATION 2
            /*
            float dx = fcost_n_e_s_w.y - fcost_cur;
            float dy = fcost_n_e_s_w.x - fcost_cur;
            return math.normalizesafe(new float2(-dx, -dy));*/

            //IMPLEMENTATON 3

            if (fcost_n_e_s_w.x > fcost_cur & fcost_n_e_s_w.z > fcost_cur)
            {
                FlowField[index] = fcost_n_e_s_w.y < fcost_n_e_s_w.w ? new float2(1, 0) : new float2(-1, 0);
            }
            else if (fcost_n_e_s_w.y > fcost_cur & fcost_n_e_s_w.w > fcost_cur)
            {
                FlowField[index] = fcost_n_e_s_w.x < fcost_n_e_s_w.z ? new float2(0, 1) : new float2(0, -1);
            }
            else
            {
                float dx = fcost_n_e_s_w.y - fcost_cur;
                float dy = fcost_n_e_s_w.x - fcost_cur;

                dx = math.select(math.min(dx, 1000), math.max(dx, -1000), dx < 0);
                dy = math.select(math.min(dy, 1000), math.max(dy, -1000), dy < 0);

                FlowField[index] = math.normalizesafe(new float2(-dx, -dy));
            }
        }
    }

    [BurstCompile]
    struct Job_Djk : IJobParallelFor
    {
        internal int2 GridSize;
        [ReadOnly] internal NativeArrayReadOnly<DijkstraCost> DGrid;
        internal NativeArray<float2> FlowField;
        public void Execute(int index)
        {
            int gridTileCnt = GridSize.x * GridSize.y;

            int4 idx_n_e_s_w = index + new int4(GridSize.x, 1, -GridSize.x, -1);
            int4 idx_ne_se_sw_nw = idx_n_e_s_w + new int4(1, -GridSize.x, -1, GridSize.x);
            bool4 overflow_n_e_s_w = new bool4
            {
                x = idx_n_e_s_w.x >= gridTileCnt,
                y = (index + 1) % GridSize.x == 0,
                z = idx_n_e_s_w.z < 0,
                w = index % GridSize.x == 0
            };
            bool4 overflow_ne_se_sw_nw = new bool4
            {
                x = overflow_n_e_s_w.x | overflow_n_e_s_w.y,
                y = overflow_n_e_s_w.z | overflow_n_e_s_w.y,
                z = overflow_n_e_s_w.z | overflow_n_e_s_w.w,
                w = overflow_n_e_s_w.x | overflow_n_e_s_w.w,
            };

            float4 fcost_n_e_s_w = float.MaxValue;
            float4 fcost_ne_se_sw_nw = float.MaxValue;

            float fcost_cur = DGrid[index].Cost;
            if (!overflow_n_e_s_w.x) fcost_n_e_s_w.x = DGrid[idx_n_e_s_w.x].Cost;
            if (!overflow_n_e_s_w.y) fcost_n_e_s_w.y = DGrid[idx_n_e_s_w.y].Cost;
            if (!overflow_n_e_s_w.z) fcost_n_e_s_w.z = DGrid[idx_n_e_s_w.z].Cost;
            if (!overflow_n_e_s_w.w) fcost_n_e_s_w.w = DGrid[idx_n_e_s_w.w].Cost;

            if (!overflow_ne_se_sw_nw.x) fcost_ne_se_sw_nw.x = DGrid[idx_ne_se_sw_nw.x].Cost;
            if (!overflow_ne_se_sw_nw.y) fcost_ne_se_sw_nw.y = DGrid[idx_ne_se_sw_nw.y].Cost;
            if (!overflow_ne_se_sw_nw.z) fcost_ne_se_sw_nw.z = DGrid[idx_ne_se_sw_nw.z].Cost;
            if (!overflow_ne_se_sw_nw.w) fcost_ne_se_sw_nw.w = DGrid[idx_ne_se_sw_nw.w].Cost;


            float minCost = fcost_cur;
            float2 dir = 0;

            if(fcost_n_e_s_w.x < minCost)
            {
                minCost = fcost_n_e_s_w.x;
                dir = new float2(0, 1);
            }
            if(fcost_n_e_s_w.y < minCost)
            {
                minCost = fcost_n_e_s_w.y;
                dir = new float2(1, 0);
            }
            if (fcost_n_e_s_w.z < minCost)
            {
                minCost = fcost_n_e_s_w.z;
                dir = new float2(0, -1);
            }
            if (fcost_n_e_s_w.w < minCost)
            {
                minCost = fcost_n_e_s_w.w;
                dir = new float2(-1, 0);
            }

            if (fcost_ne_se_sw_nw.x < minCost & fcost_n_e_s_w.x != float.MaxValue & fcost_n_e_s_w.y != float.MaxValue)
            {
                minCost = fcost_ne_se_sw_nw.x;
                dir = new float2(1, 1);
            }
            if (fcost_ne_se_sw_nw.y < minCost & fcost_n_e_s_w.z != float.MaxValue & fcost_n_e_s_w.y != float.MaxValue)
            {
                minCost = fcost_ne_se_sw_nw.y;
                dir = new float2(1, -1);
            }
            if (fcost_ne_se_sw_nw.z < minCost & fcost_n_e_s_w.z != float.MaxValue & fcost_n_e_s_w.w != float.MaxValue)
            {
                minCost = fcost_ne_se_sw_nw.z;
                dir = new float2(-1, -1);
            }
            if (fcost_ne_se_sw_nw.w < minCost & fcost_n_e_s_w.x != float.MaxValue & fcost_n_e_s_w.w != float.MaxValue)
            {
                minCost = fcost_ne_se_sw_nw.w;
                dir = new float2(-1, 1);
            }

            FlowField[index] = math.normalizesafe(dir);
        }
    }
}