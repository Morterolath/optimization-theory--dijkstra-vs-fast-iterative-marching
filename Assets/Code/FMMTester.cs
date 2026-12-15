using UnityEngine;
using Unity.Mathematics;
using ManagedCollectionsExtended;
using Unity.Collections;
using NativeCollectionsExtended;
using GraphicsHelper;
public class FMMTester : MonoBehaviour
{
    [Header("Grid Params")]
    [SerializeField] float3 _gridStartPosition;
    [SerializeField] int2 _gridSize;
    [SerializeField] float _gridTileSize;

    [Header("Cost Noise Params")]
    [SerializeField] float _noiseScale;
    [SerializeField] float2 _noiseTexSize;
    [SerializeField] float2 _noiseOrigin;
    [SerializeField] float _unwalkableThreshold;
    [SerializeField] float _costIncreaseThreshold;

    [Header("Operations")]
    [SerializeField] internal DistanceAlgo Algorithm = DistanceAlgo.FastMarching;

    [Header("VdbInput")]
    [SerializeField] internal bool _debugCost;
    [SerializeField] internal bool _debugWalkability;
    [SerializeField] internal bool _debugGeodesicDistance;
    [SerializeField] float _geoCostDebugCutoff;
    [SerializeField] internal bool _debugFlow;
    [SerializeField] internal bool _debugPath;
    [SerializeField] Material _gridLineMaterial;
    [SerializeField] Material _gridTerrainMaterial;
    [SerializeField] Material _costGridWalkabiltyMaterial;
    [SerializeField] Material _costGridCostMaterial;
    [SerializeField] Material _geoCostValMaterial;
    [SerializeField] Material _geoCostColorMaterial;
    [SerializeField] Material _flowMaterial;
    [SerializeField] Material _pathMaterial;
    [SerializeField] Mesh _pointMesh;
    [SerializeField] Material _goalPointMat;
    [SerializeField] Material _sourcePointMat;

    [Header("Goals and Sources for Testing")]
    [SerializeField] int2[] _goals;
    [SerializeField] int2[] _sources;

    ManagedList<Mesh> _lineMeshes_gridVDbg;
    ManagedList<Mesh> _walkabilityMeshes_costGridVdbg;
    ManagedList<Mesh> _costMeshes_costGridVdbg;
    Mesh _terrainMesh_gridVDbg;
    GridData _gridData;

    FastMarchingCalculator _fmCalculator;
    DijkstraCalculator _djkCalculator;
    FlowFieldCalculator _ffCalculator;
    PathPlotter _pathPlotter;

    GeodesicDistanceVDebugger _fmDebugger;
    FlowFieldVisualDebugger _ffDebugger;
    PathVisualDebugger _pathDebugger;

    private void Awake()
    {
        _gridSize = math.max(1, _gridSize);
        _gridTileSize = math.max(_gridTileSize, 0.1f);

        Application.targetFrameRate = 165;
        QualitySettings.vSyncCount = 1;

        GraphicsHelperTryInitializeProcedure.Run();

        _gridData = new GridData(Allocator.Persistent, new float2(_gridStartPosition.x, _gridStartPosition.z), _gridSize, _gridTileSize);

        _lineMeshes_gridVDbg = new ManagedList<Mesh>();
        _walkabilityMeshes_costGridVdbg = new ManagedList<Mesh>();
        _costMeshes_costGridVdbg = new ManagedList<Mesh>();

        _fmCalculator = new FastMarchingCalculator(_gridSize);
        _djkCalculator = new DijkstraCalculator(_gridSize);
        _ffCalculator = new FlowFieldCalculator(_gridSize);
        _pathPlotter = new PathPlotter(Allocator.Persistent);

        _fmDebugger = new GeodesicDistanceVDebugger();
        _ffDebugger = new FlowFieldVisualDebugger();
        _pathDebugger = new PathVisualDebugger();
    }
    void Start()
    {
        GridInfo info = _gridData.GridInfo.Value;

        CostGridInitializeWithNoiseProcedure.Run(_gridData.CostGrid, info.GridSize, _noiseScale, _noiseTexSize, _noiseOrigin, _unwalkableThreshold,
            _costIncreaseThreshold);

        FieldGridVDbgMeshCreateProcedure.Run(info.GridStartPos, info.GridSize, info.TileSize, _lineMeshes_gridVDbg, out _terrainMesh_gridVDbg);

        CostGridVDbgMeshCreateProcedure.Run(new NativeArrayReadOnly<TileCost>(_gridData.CostGrid), info.GridSize, info.TileSize, _walkabilityMeshes_costGridVdbg,
            _costMeshes_costGridVdbg);

        //PrintGoalsAndSources(_gridData.CostGrid, info.GridSize);
        /*
        TestCostsToGoal(_goals, _sources, _pathPlotter, _fmCalculator, _djkCalculator, _ffCalculator, new NativeArrayReadOnly<TileCost>(_gridData.CostGrid),
            info.GridSize, info.TileSize);*/
    }

    void Update()
    {
        GridInfo info = _gridData.GridInfo.Value;

        if(Algorithm == DistanceAlgo.FastMarching)
        {
            _fmCalculator.Run(_gridStartPosition, new NativeArrayReadOnly<TileCost>(_gridData.CostGrid), info.GridSize, info.TileSize);
            _ffCalculator.CalculateFromFastMarching(new NativeArrayReadOnly<FMCost>(_fmCalculator.FMGrid), _fmCalculator.Version, info.GridSize);
        }
        if(Algorithm == DistanceAlgo.Dijkstra)
        {
            _djkCalculator.Run(_gridStartPosition, info.TileSize, info.GridSize, new NativeArrayReadOnly<TileCost>(_gridData.CostGrid));
            _ffCalculator.CalculateFromDijkstra(new NativeArrayReadOnly<DijkstraCost>(_djkCalculator.DCosts), _djkCalculator.Version, info.GridSize);
        }
        
        _pathPlotter.PlotPath(
            new NativeArrayReadOnly<float2>(_ffCalculator.FlowField), 
            _ffCalculator.Version, 
            Algorithm == DistanceAlgo.FastMarching ? _fmCalculator.Goal : _djkCalculator.Goal, 
            _gridStartPosition,
            info.GridSize, 
            info.TileSize);

        if (_debugCost)
        {
            DrawCostVdbgMeshesProcedure.Run(_gridStartPosition, _costMeshes_costGridVdbg.AsReadOnlySpan(), _costGridCostMaterial);
        }

        if (_debugWalkability)
        {
            DrawWalkabilityVdbgMeshesProcedure.Run(_gridStartPosition, _walkabilityMeshes_costGridVdbg.AsReadOnlySpan(), _costGridWalkabiltyMaterial);
        }

        if (_debugGeodesicDistance)
        {
            if(Algorithm == DistanceAlgo.FastMarching)
                _fmDebugger.Run_FastMarching(_fmCalculator.Version, _gridStartPosition, info.GridSize, info.TileSize, _geoCostDebugCutoff,
                    new NativeArrayReadOnly<FMCost>(_fmCalculator.FMGrid), _geoCostValMaterial, _geoCostColorMaterial);
            if(Algorithm == DistanceAlgo.Dijkstra)
                _fmDebugger.Run_Dijkstra(_djkCalculator.Version, _gridStartPosition, info.GridSize, info.TileSize, _geoCostDebugCutoff,
                    new NativeArrayReadOnly<DijkstraCost>(_djkCalculator.DCosts), _geoCostValMaterial, _geoCostColorMaterial);
        }
        
        if (_debugFlow)
        {
            _ffDebugger.Run(_ffCalculator.Version, _gridStartPosition, info.GridSize, info.TileSize,
                new NativeArrayReadOnly<float2>(_ffCalculator.FlowField), _flowMaterial);
        }

        if (_debugPath)
            _pathDebugger.Draw(_gridStartPosition, _pathPlotter.Version, new NativeArrayReadOnly<float2>(_pathPlotter.Points.AsArray()), _pathMaterial);

        DrawGridVdbgMeshesProcedure.Run(_lineMeshes_gridVDbg.AsReadOnlySpan(), _terrainMesh_gridVDbg, _gridLineMaterial, _gridTerrainMaterial, _gridStartPosition);

        //DebugGoalsAndSources(_pointMesh, _goalPointMat, _sourcePointMat, _gridStartPosition, _gridTileSize, _goals, _sources);

        //TestDistancError(_djkCalculator.DCosts, _gridData.CostGrid, _gridSize, _djkCalculator.Goal);
        /*
        TestPerf(_goals, _sources, _pathPlotter, _fmCalculator, _djkCalculator, _ffCalculator, new NativeArrayReadOnly<TileCost>(_gridData.CostGrid),
            info.GridSize, info.TileSize);*/
    }
    static void DebugGoalsAndSources(Mesh pointMesh, Material goalMat, Material sourceMat, float3 gridStartPos, float tileSize, int2[] goals, int2[] sources)
    {
        for(int i = 0; i < goals.Length; i++)
        {
            float2 p2 = goals[i] * (float2)tileSize + tileSize / 2;
            float3 p3 = gridStartPos +  new float3(p2.x, 0, p2.y);

            float4x4 trs = float4x4.TRS(p3, quaternion.identity, 1);

            RenderParams rp = new RenderParams(goalMat);

            Graphics.RenderMesh(in rp, pointMesh, 0, trs);
        }
        for(int i = 0; i < sources.Length; i++)
        {
            float2 p2 = sources[i] * (float2)tileSize + tileSize / 2;
            float3 p3 = gridStartPos +  new float3(p2.x, 0, p2.y);

            float4x4 trs = float4x4.TRS(p3, quaternion.identity, 1);

            RenderParams rp = new RenderParams(sourceMat);

            Graphics.RenderMesh(in rp, pointMesh, 0, trs);
        }
    }
    static void PrintGoalsAndSources(NativeArray<TileCost> costGrid, int2 gridSize)
    {
        int2x2[] intervals = new int2x2[] {
            new int2x2(new int2(0, 0), new int2(250, 250)),
            new int2x2(new int2(0,250),new int2(250,512)),
            new int2x2(new int2(250,250), new int2(512,512)),
            new int2x2(new int2(250,0),new int2(512,250)),
            new int2x2(new int2(125,125),new int2(375,375)),
        };

        UnityEngine.Debug.Log("SOURCES:");
        for(int i = 0; i < intervals.Length; i++)
        {
            int2 segmentStart = intervals[i].c0;
            int2 segmentSize = intervals[i].c1 - intervals[i].c0 - 1;

            while (true)
            {
                int x = segmentStart.x + UnityEngine.Random.Range(0, segmentSize.x);
                int y = segmentStart.y + UnityEngine.Random.Range(0, segmentSize.y);
                int2 idx2d = new int2(x, y);
                int idx1d = idx2d.y * gridSize.x + idx2d.x;

                if (!costGrid[idx1d].Equals(TileCost.UNWALKABLE))
                {
                    UnityEngine.Debug.Log(idx2d);
                    break;
                }
            }
        }

        UnityEngine.Debug.Log("GOALS:");
        for(int i = 0; i < intervals.Length; i++)
        {
            int2 segmentStart = intervals[i].c0;
            int2 segmentSize = intervals[i].c1 - intervals[i].c0 - 1;

            while (true)
            {
                int x = segmentStart.x + UnityEngine.Random.Range(0, segmentSize.x);
                int y = segmentStart.y + UnityEngine.Random.Range(0, segmentSize.y);
                int2 idx2d = new int2(x, y);
                int idx1d = idx2d.y * gridSize.x + idx2d.x;

                if (!costGrid[idx1d].Equals(TileCost.UNWALKABLE))
                {
                    UnityEngine.Debug.Log(idx2d);
                    break;
                }
            }
        }
    }

    static void TestDistancError(NativeArray<FMCost> fmGrid, NativeArray<TileCost> costGrid, int2 gridSize, int2 goal)
    {
        if (goal.Equals(-1))
            return;
        float2 goalPoint = goal;

        const float DISTANCE_1 = 100f;
        const float DISTANCE_2 = 300f;

        float errorAcc = 0;
        int tileCnt = 0;

        for(int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                int2 idx2d = new int2(x, y);
                float2 point2d = idx2d;
                float eucDist = math.distance(point2d, goalPoint);

                if (eucDist >= DISTANCE_1)
                    continue;
                if (eucDist < 0.01f)
                    continue;

                int idx1d = idx2d.y * gridSize.x + idx2d.x;
                if (costGrid[idx1d].Val == 0)
                    continue;

                float calcDist = fmGrid[idx1d].Cost;

                errorAcc = errorAcc + (calcDist - eucDist) / eucDist;
                tileCnt++;
            }
        }

        UnityEngine.Debug.Log($"Avg Error between 0,100: {errorAcc / tileCnt} ({errorAcc}, {tileCnt})");

        errorAcc = 0;
        tileCnt = 0;

        for(int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                int2 idx2d = new int2(x, y);
                float2 point2d = idx2d;
                float eucDist = math.distance(point2d, goalPoint);

                if (eucDist >= DISTANCE_2 | eucDist < DISTANCE_1)
                    continue;
                if (eucDist < 0.01f)
                    continue;

                int idx1d = idx2d.y * gridSize.x + idx2d.x;
                if (costGrid[idx1d].Val == 0)
                    continue;

                float calcDist = fmGrid[idx1d].Cost;

                errorAcc = errorAcc + (calcDist - eucDist) / eucDist;
                tileCnt++;
            }
        }

        UnityEngine.Debug.Log($"Avg Error between 100,300: {errorAcc / tileCnt} ({errorAcc}, {tileCnt})");

        errorAcc = 0;
        tileCnt = 0;

        for(int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                int2 idx2d = new int2(x, y);
                float2 point2d = idx2d;
                float eucDist = math.distance(point2d, goalPoint);

                if (eucDist < DISTANCE_2)
                    continue;
                if (eucDist < 0.01f)
                    continue;

                int idx1d = idx2d.y * gridSize.x + idx2d.x;
                if (costGrid[idx1d].Val == 0)
                    continue;

                float calcDist = fmGrid[idx1d].Cost;

                errorAcc = errorAcc + (calcDist - eucDist) / eucDist;
                tileCnt++;
            }
        }

        UnityEngine.Debug.Log($"Avg Error between 300,max: {errorAcc / tileCnt} ({errorAcc}, {tileCnt})");
    }

    static void TestDistancError(NativeArray<DijkstraCost> fmGrid, NativeArray<TileCost> costGrid, int2 gridSize, int2 goal)
    {
        if (goal.Equals(-1))
            return;
        float2 goalPoint = goal;

        const float DISTANCE_1 = 100f;
        const float DISTANCE_2 = 300f;

        float errorAcc = 0;
        int tileCnt = 0;

        for(int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                int2 idx2d = new int2(x, y);
                float2 point2d = idx2d;
                float eucDist = math.distance(point2d, goalPoint);

                if (eucDist >= DISTANCE_1)
                    continue;
                if (eucDist < 0.01f)
                    continue;

                int idx1d = idx2d.y * gridSize.x + idx2d.x;
                if (costGrid[idx1d].Val == 0)
                    continue;

                float calcDist = fmGrid[idx1d].Cost;

                errorAcc = errorAcc + (calcDist - eucDist) / eucDist;
                tileCnt++;
            }
        }

        UnityEngine.Debug.Log($"Avg Error between 0,100: {errorAcc / tileCnt} ({errorAcc}, {tileCnt})");

        errorAcc = 0;
        tileCnt = 0;

        for(int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                int2 idx2d = new int2(x, y);
                float2 point2d = idx2d;
                float eucDist = math.distance(point2d, goalPoint);

                if (eucDist >= DISTANCE_2 | eucDist < DISTANCE_1)
                    continue;
                if (eucDist < 0.01f)
                    continue;

                int idx1d = idx2d.y * gridSize.x + idx2d.x;
                if (costGrid[idx1d].Val == 0)
                    continue;

                float calcDist = fmGrid[idx1d].Cost;

                errorAcc = errorAcc + (calcDist - eucDist) / eucDist;
                tileCnt++;
            }
        }

        UnityEngine.Debug.Log($"Avg Error between 100,300: {errorAcc / tileCnt} ({errorAcc}, {tileCnt})");

        errorAcc = 0;
        tileCnt = 0;

        for(int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                int2 idx2d = new int2(x, y);
                float2 point2d = idx2d;
                float eucDist = math.distance(point2d, goalPoint);

                if (eucDist < DISTANCE_2)
                    continue;
                if (eucDist < 0.01f)
                    continue;

                int idx1d = idx2d.y * gridSize.x + idx2d.x;
                if (costGrid[idx1d].Val == 0)
                    continue;

                float calcDist = fmGrid[idx1d].Cost;

                errorAcc = errorAcc + (calcDist - eucDist) / eucDist;
                tileCnt++;
            }
        }

        UnityEngine.Debug.Log($"Avg Error between 300,max: {errorAcc / tileCnt} ({errorAcc}, {tileCnt})");
    }
    static void TestCostsToGoal(int2[] goals, int2[] sources, PathPlotter pathPlotter, FastMarchingCalculator fmCalculator, DijkstraCalculator djkCalculator,
        FlowFieldCalculator ffCalculator, NativeArrayReadOnly<TileCost> costGrid, int2 gridSize, float tileSize)
    {
        UnityEngine.Debug.Log("");
        UnityEngine.Debug.Log("");
        UnityEngine.Debug.Log("");

        UnityEngine.Debug.Log("-----FM");
        for(int i = 0; i < goals.Length; i++)
        {
            int2 goal = goals[i];
            UnityEngine.Debug.Log($"ForGoal: {goal}");

            fmCalculator.Run(0, costGrid, gridSize, tileSize, goal);
            ffCalculator.CalculateFromFastMarching(new NativeArrayReadOnly<FMCost>(fmCalculator.FMGrid), fmCalculator.Version, gridSize);

            for(int j = 0; j < sources.Length; j++)
            {
                int2 source = sources[j];
                pathPlotter.PlotPath(new NativeArrayReadOnly<float2>(ffCalculator.FlowField), goal, 0, gridSize, tileSize, source);

                NativeArray<float2> points = pathPlotter.Points.AsArray();
                float costAcc = 0;

                for(int k = 0; k < points.Length - 1; k++)
                {
                    float2 p1 = points[k];
                    float2 p2 = points[k + 1];

                    int2 idx2d = (int2)math.floor(p1 / tileSize);
                    int idx1d = idx2d.y * gridSize.x + idx2d.x;

                    float distance = math.distance(p1, p2);

                    costAcc += ((float)costGrid[idx1d].Val) * distance;
                }

                UnityEngine.Debug.Log($"{source} : {costAcc}");
            }
        }

        UnityEngine.Debug.Log("-----DJK");
        for(int i = 0; i < goals.Length; i++)
        {
            int2 goal = goals[i];
            UnityEngine.Debug.Log($"ForGoal: {goal}");

            djkCalculator.Run(0, tileSize, gridSize, costGrid, goal);
            ffCalculator.CalculateFromDijkstra(new NativeArrayReadOnly<DijkstraCost>(djkCalculator.DCosts), djkCalculator.Version, gridSize);

            for(int j = 0; j < sources.Length; j++)
            {
                int2 source = sources[j];
                pathPlotter.PlotPath(new NativeArrayReadOnly<float2>(ffCalculator.FlowField), goal, 0, gridSize, tileSize, source);

                NativeArray<float2> points = pathPlotter.Points.AsArray();
                float costAcc = 0;

                for(int k = 0; k < points.Length - 1; k++)
                {
                    float2 p1 = points[k];
                    float2 p2 = points[k + 1];

                    int2 idx2d = (int2)math.floor(p1 / tileSize);
                    int idx1d = idx2d.y * gridSize.x + idx2d.x;

                    float distance = math.distance(p1, p2);

                    costAcc += ((float)costGrid[idx1d].Val) * distance;
                }

                UnityEngine.Debug.Log($"{source} : {costAcc}");
            }
        }
    }
    static void TestPerf(int2[] goals, int2[] sources, PathPlotter pathPlotter, FastMarchingCalculator fmCalculator, DijkstraCalculator djkCalculator,
        FlowFieldCalculator ffCalculator, NativeArrayReadOnly<TileCost> costGrid, int2 gridSize, float tileSize)
    {
        const int TEST_COUNT = 100;

        UnityEngine.Debug.Log("");
        UnityEngine.Debug.Log("");
        UnityEngine.Debug.Log("");

        UnityEngine.Debug.Log("Tests");

        UnityEngine.Debug.Log("    FM:");
        for (int i = 0; i < goals.Length; i++)
        {
            int2 goal = goals[i];

            double ms_fm = 0;
            double ms_ff = 0;

            for(int j = 0; j < TEST_COUNT; j++)
                fmCalculator.Run(0, costGrid, gridSize, tileSize, goal, ref ms_fm);

            for(int j = 0; j < TEST_COUNT; j++)
                ffCalculator.CalculateFromFastMarching(new NativeArrayReadOnly<FMCost>(fmCalculator.FMGrid), fmCalculator.Version, gridSize, ref ms_ff);

            UnityEngine.Debug.Log($"{goal} : {ms_fm / TEST_COUNT} , {ms_ff / TEST_COUNT}");
        }

        UnityEngine.Debug.Log("    DJK:");
        for (int i = 0; i < goals.Length; i++)
        {
            int2 goal = goals[i];

            double ms_djk = 0;
            double ms_ff = 0;

            for(int j = 0; j < TEST_COUNT; j++)
                djkCalculator.Run(0, tileSize, gridSize, costGrid, goal, ref ms_djk);

            for(int j = 0; j < TEST_COUNT; j++)
                ffCalculator.CalculateFromDijkstra(new NativeArrayReadOnly<DijkstraCost>(djkCalculator.DCosts), djkCalculator.Version, gridSize, ref ms_ff);

            UnityEngine.Debug.Log($"{goal} : {ms_djk / TEST_COUNT} , {ms_ff / TEST_COUNT}");
        }
    }
}
internal enum DistanceAlgo
{
    Dijkstra,
    FastMarching,
}
