using NativeCollectionsExtended;
using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

internal class PathPlotter
{
    internal NativeList<float2> Points;
    internal uint Version;
    internal PathPlotter(Allocator allocator)
    {
        Points = new NativeList<float2>(allocator);
        Version = 0;
    }
    internal void PlotPath(NativeArrayReadOnly<float2> flowField, uint flowFieldVersion, int2 goal, float3 gridStart, int2 gridSize, float tileSize)
    {
        if (!Input.GetMouseButton(1))
            return;

        int2 source = -1;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, gridStart);
        if (plane.Raycast(ray, out float distance))
        {
            float3 intersection = ray.GetPoint(distance);
            float3 intersection_fromStart = intersection - gridStart;
            float2 intersection_fromStart_2d = new float2(intersection_fromStart.x, intersection_fromStart.z);
            source = (int2)math.floor(intersection_fromStart_2d / tileSize);
        }

        if (math.any(source < 0) | math.any(source >= gridSize))
            return;

        if (math.any(goal < 0) | math.any(goal >= gridSize))
            return;


        Points.Clear();
        Version++;

        int loopCnt = 1000000;

        float2 position = source * (float2)tileSize + tileSize / 2;
        int2 index2d = source;

        while (!index2d.Equals(goal))
        {
            loopCnt--;
            if (loopCnt == 0)
            {
                UnityEngine.Debug.Log("Infinite loop");
                Points.Clear();
                return;
            }

            int index1d = index2d.y * gridSize.x + index2d.x;
            float2 direction = flowField[index1d];

            float2 newPosition = position + (direction * 0.1f);

            Points.Add(newPosition);

            position = newPosition;
            index2d = (int2)math.floor(position / tileSize);
        }
    }
    internal void PlotPath(NativeArrayReadOnly<float2> flowField, int2 goal, float3 gridStart, int2 gridSize, float tileSize, int2 source)
    {
        Points.Clear();
        Version++;

        int loopCnt = 1000000;

        float2 position = source * (float2)tileSize + tileSize / 2;
        int2 index2d = source;

        while (!index2d.Equals(goal))
        {
            loopCnt--;
            if (loopCnt == 0)
            {
                UnityEngine.Debug.Log("Infinite loop");
                Points.Clear();
                return;
            }

            int index1d = index2d.y * gridSize.x + index2d.x;
            float2 direction = flowField[index1d];

            float2 newPosition = position + (direction * 0.1f);

            Points.Add(newPosition);

            position = newPosition;
            index2d = (int2)math.floor(position / tileSize);
        }
    }
}
internal class PathVisualDebugger
{
    Mesh _mesh;
    uint _lastPathPlotterVersion;
    internal PathVisualDebugger()
    {
        _mesh = new Mesh();
        _lastPathPlotterVersion = 0;
    }
    internal void Draw(float3 gridStartPos, uint pathPlotterVersion, NativeArrayReadOnly<float2> plotPoints, Material material)
    {
        if (_lastPathPlotterVersion != pathPlotterVersion)
            BuildMesh(_mesh, plotPoints);
        _lastPathPlotterVersion = pathPlotterVersion;

        float4x4 objToWorld = float4x4.TRS(gridStartPos + new float3(0, 0.1f, 0), quaternion.identity, 1);

        RenderParams rp = new RenderParams(material);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        Graphics.RenderMesh(in rp, _mesh, 0, objToWorld);
    }
    static void BuildMesh(Mesh mesh_out, NativeArrayReadOnly<float2> plottedPoints)
    {
        if (plottedPoints.Length < 2)
            return;

        NativeArray<float3> verticies = new NativeArray<float3>((plottedPoints.Length - 1) * 2, Allocator.Temp);
        NativeArray<int> indicies = new NativeArray<int>((plottedPoints.Length - 1) * 2, Allocator.Temp);

        int vertIdx = 0;
        int indexIdx = 0;

        for (int i = 0; i < plottedPoints.Length - 1; i++)
        {
            float2 cur = plottedPoints[i];
            float2 next = plottedPoints[i + 1];

            int idx_cur = vertIdx++;
            int idx_next = vertIdx++;

            verticies[idx_cur] = new float3(cur.x, 0, cur.y);
            verticies[idx_next] = new float3(next.x, 0, next.y);

            indicies[indexIdx++] = idx_cur;
            indicies[indexIdx++] = idx_next;
        }

        mesh_out.Clear();
        mesh_out.SetVertices(verticies);
        mesh_out.SetIndices(indicies, MeshTopology.Lines, 0);
    }

}
