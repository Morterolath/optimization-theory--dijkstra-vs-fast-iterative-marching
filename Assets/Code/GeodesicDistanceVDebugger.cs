using GraphicsHelper;
using ManagedCollectionsExtended;
using NativeCollectionsExtended;
using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

internal class GeodesicDistanceVDebugger
{
    ManagedList<Mesh> _meshes_costVal;
    ManagedList<Mesh> _meshes_costColor;
    NativeList<float3> _vertBuffer_costVal;
    NativeList<int> _indexBuffer_costVal;
    NativeList<float2> _uvBuffer_costVal;
    uint _lastFMVersion;
    uint _lastDjkVersion;
    internal GeodesicDistanceVDebugger()
    {
        _meshes_costVal = new ManagedList<Mesh>();
        _meshes_costColor = new ManagedList<Mesh>();
        _vertBuffer_costVal = new NativeList<float3>(Allocator.Persistent);
        _indexBuffer_costVal = new NativeList<int>(Allocator.Persistent);
        _uvBuffer_costVal = new NativeList<float2>(Allocator.Persistent);
        _lastFMVersion = 0;
        _lastDjkVersion = 0;
    }
    internal void Run_FastMarching(uint fmVersion, float3 gridStartPos, int2 gridSize, float tileSize, float vdbgCostCutoff, NativeArrayReadOnly<FMCost> fmGrid, 
        Material material_costVal, Material material_costColor)
    {
        if (_lastFMVersion != fmVersion)
        {
            NativeArray<float> distanceGrid = new NativeArray<float>(fmGrid.Length, Allocator.Temp);
            for (int i = 0; i < distanceGrid.Length; i++) distanceGrid[i] = fmGrid[i].Cost;

            BuildCostValueMeshes(gridSize, tileSize, vdbgCostCutoff, new NativeArrayReadOnly<float>(distanceGrid), _meshes_costVal, _vertBuffer_costVal, 
                _indexBuffer_costVal, _uvBuffer_costVal);
            BuildCostColorMeshes(gridSize, tileSize, new NativeArrayReadOnly<float>(distanceGrid), _meshes_costColor);
        }

        _lastFMVersion = fmVersion;

        Draw(gridStartPos, _meshes_costVal, _meshes_costColor, material_costVal, material_costColor);
    }
    internal void Run_Dijkstra(uint djkVersion, float3 gridStartPos, int2 gridSize, float tileSize, float vdbgCostCutoff, NativeArrayReadOnly<DijkstraCost> dGrid, 
        Material material_costVal, Material material_costColor)
    {
        if (_lastDjkVersion != djkVersion)
        {
            NativeArray<float> distanceGrid = new NativeArray<float>(dGrid.Length, Allocator.Temp);
            for (int i = 0; i < distanceGrid.Length; i++) distanceGrid[i] = dGrid[i].Cost;

            BuildCostValueMeshes(gridSize, tileSize, vdbgCostCutoff, new NativeArrayReadOnly<float>(distanceGrid), _meshes_costVal, _vertBuffer_costVal, 
                _indexBuffer_costVal, _uvBuffer_costVal);
            BuildCostColorMeshes(gridSize, tileSize, new NativeArrayReadOnly<float>(distanceGrid), _meshes_costColor);
        }

        _lastDjkVersion = djkVersion;

        Draw(gridStartPos, _meshes_costVal, _meshes_costColor, material_costVal, material_costColor);
    }
    static void Draw(float3 gridStartPos, ManagedList<Mesh> meshes_costVal, ManagedList<Mesh> meshes_costColor,  Material material_costVal, Material material_costColor)
    {
        float4x4 objToWorld_costVal = float4x4.TRS(gridStartPos + new float3(0, 0.1f, 0), quaternion.identity, 1f);
        float4x4 objToWorld_costColor = float4x4.TRS(gridStartPos + new float3(0, 0.05f, 0), quaternion.identity, 1f);

        RenderParams rp_costVal = new RenderParams(material_costVal);
        rp_costVal.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        RenderParams rp_costColor = new RenderParams(material_costColor);
        rp_costColor.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        for (int i = 0; i < meshes_costVal.Length; i++)
            Graphics.RenderMesh(in rp_costVal, meshes_costVal[i], 0, objToWorld_costVal);


        for (int i = 0; i < meshes_costColor.Length; i++)
            Graphics.RenderMesh(in rp_costColor, meshes_costColor[i], 0, objToWorld_costColor);

    }
    static void BuildCostValueMeshes(int2 gridSize, float tileSize, float vdbgCostCutoff, NativeArrayReadOnly<float> distanceGrid, ManagedList<Mesh> meshes_out, 
        NativeList<float3> vertBuffer, NativeList<int> indexBuffer, NativeList<float2> uvBuffer)
    {
        for (int i = 0; i < meshes_out.Length; i++)
            Mesh.Destroy(meshes_out[i]);

        meshes_out.Clear();

        const int MESH_ROW_COL_CNT = 30;

        for (int y = 0; y < gridSize.y; y += MESH_ROW_COL_CNT)
        {
            for (int x = 0; x < gridSize.x; x += MESH_ROW_COL_CNT)
            {
                int2 gridStart_mesh = new int2(x, y);
                int2 gridSize_mesh = math.min(MESH_ROW_COL_CNT, gridSize - new int2(x, y));

                BuildCostValueMeshForSegment(gridStart_mesh, gridSize_mesh, gridSize, tileSize, vdbgCostCutoff, distanceGrid, vertBuffer, indexBuffer, uvBuffer, 
                    out Mesh mesh);
                meshes_out.Add(mesh);
            }
        }
    }
    static void BuildCostColorMeshes(int2 gridSize, float tileSize, NativeArrayReadOnly<float> distanceGrid, ManagedList<Mesh> meshes_out)
    {
        for (int i = 0; i < meshes_out.Length; i++)
            Mesh.Destroy(meshes_out[i]);

        meshes_out.Clear();

        const int MESH_ROW_COL_CNT = 50;

        NativeArray<float3> verticies = new NativeArray<float3>(MESH_ROW_COL_CNT * MESH_ROW_COL_CNT * 4, Allocator.Temp);
        NativeArray<int> indicies = new NativeArray<int>(MESH_ROW_COL_CNT * MESH_ROW_COL_CNT * 6, Allocator.Temp);
        NativeArray<float4> colors = new NativeArray<float4>(MESH_ROW_COL_CNT * MESH_ROW_COL_CNT * 4, Allocator.Temp);

        for (int y = 0; y < gridSize.y; y += MESH_ROW_COL_CNT)
        {
            for (int x = 0; x < gridSize.x; x += MESH_ROW_COL_CNT)
            {
                int2 gridStart_mesh = new int2(x, y);
                int2 gridSize_mesh = math.min(MESH_ROW_COL_CNT, gridSize - new int2(x, y));

                BuildCostColorMeshForSegment(gridStart_mesh, gridSize_mesh, gridSize, tileSize, distanceGrid, verticies, indicies, colors, 
                    out int vertCnt, out int idxCnt);

                Mesh mesh = new Mesh();
                mesh.SetVertices(verticies.GetSubArray(0, vertCnt));
                mesh.SetIndices(indicies.GetSubArray(0, idxCnt), MeshTopology.Triangles, 0);
                mesh.SetColors(colors.GetSubArray(0, vertCnt));

                meshes_out.Add(mesh);
            }
        }
    }
    static void BuildCostValueMeshForSegment(int2 gridStart_mesh, int2 gridSize_mesh, int2 gridSize, float tileSize, float vdbgCostCutoff, 
        NativeArrayReadOnly<float> distanceGrid, NativeList<float3> vertBuffer, NativeList<int> indexBuffer, NativeList<float2> uvBuffer, out Mesh mesh_out)
    {
        vertBuffer.Clear();
        indexBuffer.Clear();
        uvBuffer.Clear();


        for (int y = 0; y < gridSize_mesh.y; y++)
        {
            for (int x = 0; x < gridSize_mesh.x; x++)
            {
                int2 gridIdx_2d = gridStart_mesh + new int2(x, y);
                int gridIdx_1d = gridIdx_2d.y * gridSize.x + gridIdx_2d.x;
                float cost = distanceGrid[gridIdx_1d];
                float2 tilePos_2d = (float2)gridIdx_2d * tileSize + tileSize / 2;
                float3 tilePos_3d = new float3(tilePos_2d.x, 0f, tilePos_2d.y);

                float4x4 trs = float4x4.TRS(tilePos_3d, Quaternion.Euler(90, 0, 0), 0.25f);
                if(cost > vdbgCostCutoff)
                {
                    TextHelper.CreateMesh("BIG", trs, vertBuffer, indexBuffer, uvBuffer);
                }
                else
                {
                    TextHelper.CreateMesh(cost.ToString("F2"), trs, vertBuffer, indexBuffer, uvBuffer);
                }
            }
        }

        mesh_out = new Mesh();
        mesh_out.SetVertices(vertBuffer.AsArray());
        mesh_out.SetIndices(indexBuffer.AsArray(), MeshTopology.Triangles, 0);
        mesh_out.SetUVs(0, uvBuffer.AsArray());
        mesh_out.RecalculateNormals();
        mesh_out.RecalculateBounds();
    }
    static void BuildCostColorMeshForSegment(int2 gridStart_mesh, int2 gridSize_mesh, int2 gridSize, float tileSize, NativeArrayReadOnly<float> distanceGrid,
        NativeArray<float3> verticies_out, NativeArray<int> indicies_out, NativeArray<float4> colors_out, out int vertCnt, out int indexCnt)
    {
        vertCnt = 0;
        indexCnt = 0;

        for (int y = 0; y < gridSize_mesh.y; y++)
        {
            for (int x = 0; x < gridSize_mesh.x; x++)
            {
                int2 gridIdx_2d = gridStart_mesh + new int2(x, y);
                int gridIdx_1d = gridIdx_2d.y * gridSize.x + gridIdx_2d.x;
                float cost = distanceGrid[gridIdx_1d];

                const float COLOR_CHANGE_SIZE = 10f;
                const float COLOR_CHANGE_THRESHOLD_1 = COLOR_CHANGE_SIZE;
                const float COLOR_CHANGE_THRESHOLD_2 = COLOR_CHANGE_SIZE * 2;
                const float COLOR_CHANGE_THRESHOLD_3 = COLOR_CHANGE_SIZE * 3;

                float reminedFromReset = cost % COLOR_CHANGE_THRESHOLD_3;

                float4 color;

                if(reminedFromReset >= COLOR_CHANGE_THRESHOLD_2)
                {
                    float t = (reminedFromReset - COLOR_CHANGE_THRESHOLD_2) / COLOR_CHANGE_SIZE;
                    color = new float4(t, 1 - t, 0, 1);
                }
                else if(reminedFromReset >= COLOR_CHANGE_THRESHOLD_1)
                {
                    float t = (reminedFromReset - COLOR_CHANGE_THRESHOLD_1) / COLOR_CHANGE_SIZE;
                    color = new float4(0, t, 1-t, 1);
                }
                else
                {
                    float t = (reminedFromReset - 0) / COLOR_CHANGE_SIZE;
                    color = new float4(1-t, 0, t, 1);
                }

                float2 bl_2d = (float2)gridIdx_2d * tileSize;
                float2 tl_2d = bl_2d + new float2(0, tileSize);
                float2 tr_2d = bl_2d + new float2(tileSize, tileSize);
                float2 br_2d = bl_2d + new float2(tileSize, 0);

                int bl_idx = vertCnt++;
                int tl_idx = vertCnt++;
                int tr_idx = vertCnt++;
                int br_idx = vertCnt++;

                verticies_out[bl_idx] = new float3(bl_2d.x, 0f, bl_2d.y);
                verticies_out[tl_idx] = new float3(tl_2d.x, 0f, tl_2d.y);
                verticies_out[tr_idx] = new float3(tr_2d.x, 0f, tr_2d.y);
                verticies_out[br_idx] = new float3(br_2d.x, 0f, br_2d.y);

                colors_out[bl_idx] = color;
                colors_out[tl_idx] = color;
                colors_out[tr_idx] = color;
                colors_out[br_idx] = color;

                indicies_out[indexCnt++] = bl_idx;
                indicies_out[indexCnt++] = tl_idx;
                indicies_out[indexCnt++] = br_idx;
                indicies_out[indexCnt++] = tl_idx;
                indicies_out[indexCnt++] = tr_idx;
                indicies_out[indexCnt++] = br_idx;
            }
        }
    }
}
