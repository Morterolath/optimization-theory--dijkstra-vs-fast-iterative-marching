using NativeCollectionsExtended;
using System;
using System.Collections.Generic;
using System.Text;
using Unity.Collections;
using Unity.Mathematics;

internal static class ExperimentTester
{
    //CHANGES
    //Now I only care about 512x512
    //Goals are randomly selected
    //Sources are randomly selected

    //TEST
    //Grid: 512x512
    //Fully walkable, obstructed, and obstructed + costly walkable for each
    //10 manual goals for each

    //Distance field
    //?Compare distance fields to euclidian distances for fully walkables

    //Paths
    //10 paths each
    //manual sources
    //calculate traversal costs

    //Performance
    //Warmup before
    //Measure fm, djk, and flow field for each
    //Repeat 1000 times, find average
    /*
    static readonly int2[] GOALS = null;
    static readonly int2[] SOURCES = null;
    static readonly int2 GRID_SIZE = new int2(512, 512);
    internal static void Test_DistanceFieldsAndPaths(float noiseScale, float2 noiseTexSize, float2 noiseOrigin, float unwalkableThreshold,
        float costIncreaseThreshold)
    {
        int2 gridSize = GRID_SIZE;
        GridData gridData = new GridData(Allocator.Persistent, 0, gridSize, 1f);
        GridInfo info = gridData.GridInfo.Value;

        FastMarchingCalculator fmCalculator = new FastMarchingCalculator(gridSize);
        DijkstraCalculator djkCalculator = new DijkstraCalculator(gridSize);
        FlowFieldCalculator ffCalculator = new FlowFieldCalculator(gridSize);
        PathPlotter pathPlotter = new PathPlotter(Allocator.Persistent);

        NativeList<float> fmPathCostEachPath = new NativeList<float>(Allocator.Temp);
        NativeList<float> djkPathCostEachPath = new NativeList<float>(Allocator.Temp);

        //FULLY WALKABLE
        {

            CostGridInitializeWithNoiseProcedure.Run(gridData.CostGrid, info.GridSize, 0, noiseTexSize, noiseOrigin, unwalkableThreshold,
                costIncreaseThreshold);

            for (int goalIdx = 0; goalIdx < GOALS.Length; goalIdx++)
            {
                int2 goal = GOALS[goalIdx];

                fmCalculator.Run(0, new NativeArrayReadOnly<TileCost>(gridData.CostGrid), info.GridSize, info.TileSize, goal);
                ffCalculator.CalculateFromFastMarching(new NativeArrayReadOnly<FMCost>(fmCalculator.FMGrid), fmCalculator.Version, info.GridSize);

                //Measure paths for fm
                MeasurePathCosts(pathPlotter, goal, SOURCES, new NativeArrayReadOnly<float2>(ffCalculator.FlowField), new NativeArrayReadOnly<TileCost>(gridData.CostGrid),
                    info.GridSize, info.TileSize, fmPathCostEachPath);

                djkCalculator.Run(0, info.TileSize, info.GridSize, new NativeArrayReadOnly<TileCost>(gridData.CostGrid), goal);
                ffCalculator.CalculateFromDijkstra(new NativeArrayReadOnly<DijkstraCost>(djkCalculator.DCosts), djkCalculator.Version, info.GridSize);

                //Measure paths for djk
                MeasurePathCosts(pathPlotter, goal, SOURCES, new NativeArrayReadOnly<float2>(ffCalculator.FlowField), new NativeArrayReadOnly<TileCost>(gridData.CostGrid),
                    info.GridSize, info.TileSize, djkPathCostEachPath);

            }
        }
        //OBSTRUCTED
        {

        }

        //OBSTRUCTED + HIGH COSTS
        {

        }

        PrintResultTable(fmPathCostEachPath, djkPathCostEachPath, GOALS, SOURCES);
    }
    static void PrintResultTable(NativeArray<float> fmPathCostEachPath, NativeArray<float> djkPathCostEachPath, int2[] goals, int2[] sources)
    {
        string[] cols = new string[sources.Length];
        for (int i = 0; i < sources.Length; i++)
            cols[i] = sources[i].ToString();


        ConsoleTable table = new ConsoleTable(cols);
        for(int i = 0; i < goals.Length; i++)
        {
            string[] row_fm = new string[sources.Length + 1];
            string[] row_djk = new string[sources.Length + 1];
            
            row_fm[0] = $"FIM: {goals[i]}";
            row_djk[0] = $"Djk: {goals[i]}";
            
            for (int j = 1; j < row_fm.Length; j++)
            {
                row_fm[j] = fmPathCostEachPath[j - 1].ToString();
                row_djk[j] = djkPathCostEachPath[j - 1].ToString();
            }

            table.AddRow(row_fm);
            table.AddRow(row_djk);
        }
    }

    static void MeasurePathCosts(PathPlotter pathPlotter, int2 goal, int2[] sources, NativeArrayReadOnly<float2> flowField, NativeArrayReadOnly<TileCost> costGrid,
        int2 gridSize, float tileSize, NativeList<float> costEachPath_out)
    {
        for (int sourceIdx = 0; sourceIdx < sources.Length; sourceIdx++)
        {
            int2 source = sources[sourceIdx];

            pathPlotter.PlotPath(flowField, goal, 0, gridSize, tileSize);

            float pathCost = CalculatePathCost(new NativeArrayReadOnly<float2>(pathPlotter.Points.AsArray()), costGrid, gridSize);

            costEachPath_out.Add(pathCost);
        }

    }
    static float CalculatePathCost(NativeArrayReadOnly<float2> points, NativeArrayReadOnly<TileCost> costGrid, int2 gridSize)
    {
        float pathCost = 0;

        for(int i = 0; i < points.Length - 1; i++)
        {
            float2 point1 = points[i];
            float2 point2 = points[i + 1];

            float distance = math.distance(point1, point2);

            int2 index1_2d = (int2)math.floor(point1 / gridSize);

            int index1_1d = index1_2d.y * gridSize.y + index1_2d.x;

            byte cost = costGrid[index1_1d].Val;

            if (cost == 0)
                UnityEngine.Debug.LogError("!!!PROBLEM!!!");

            pathCost += (float)cost * distance;
        }
        return pathCost;
    }*/
}