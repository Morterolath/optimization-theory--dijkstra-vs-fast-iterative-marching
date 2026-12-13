using GraphicsHelper;
using ManagedCollectionsExtended;
using NativeCollectionsExtended;
using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.Rendering.VolumeComponent;

internal static class CostGridVDbgMeshCreateProcedure
{
    internal static void Run(NativeArrayReadOnly<TileCost> grid, int2 gridSize, float tileSize, ManagedList<Mesh> walkabilityMeshes_out,
        ManagedList<Mesh> costMeshes_out)
    {
        for (int i = 0; i < walkabilityMeshes_out.Length; i++)
            Mesh.Destroy(walkabilityMeshes_out[i]);
        for (int i = 0; i < costMeshes_out.Length; i++)
            Mesh.Destroy(costMeshes_out[i]);

        walkabilityMeshes_out.Clear();
        costMeshes_out.Clear();

        const int MESH_WALKABILITY_ROW_COL_CNT = 50;
        const int MESH_COST_ROW_COL_CNT = 50;

        NativeArray<float3> verticies = new NativeArray<float3>(MESH_WALKABILITY_ROW_COL_CNT * MESH_WALKABILITY_ROW_COL_CNT * 4, Allocator.Temp);
        NativeArray<int> indicies = new NativeArray<int>(MESH_WALKABILITY_ROW_COL_CNT * MESH_WALKABILITY_ROW_COL_CNT * 6, Allocator.Temp);
        NativeArray<float4> colors = new NativeArray<float4>(MESH_WALKABILITY_ROW_COL_CNT * MESH_WALKABILITY_ROW_COL_CNT * 4, Allocator.Temp);
        Dictionary<byte, Mesh> costToMesh = new Dictionary<byte, Mesh>();

        for (int y = 0; y < gridSize.y; y += MESH_WALKABILITY_ROW_COL_CNT)
        {
            for (int x = 0; x < gridSize.x; x += MESH_WALKABILITY_ROW_COL_CNT)
            {
                int2 gridStart_mesh = new int2(x, y);
                int2 gridSize_mesh = math.min(MESH_WALKABILITY_ROW_COL_CNT, gridSize - new int2(x, y));

                BuildWalkabilityMeshData(gridStart_mesh, gridSize_mesh, gridSize, tileSize, grid, verticies, indicies, colors, out int vertexCnt, out int indexCnt);

                Mesh mesh = new Mesh();
                mesh.SetVertices(verticies.GetSubArray(0, vertexCnt));
                mesh.SetIndices(indicies.GetSubArray(0, indexCnt), MeshTopology.Triangles, 0);
                mesh.SetColors(colors.GetSubArray(0, vertexCnt));

                walkabilityMeshes_out.Add(mesh);
            }
        }

        SetMeshForEachCost(costToMesh);

        for (int y = 0; y < gridSize.y; y += MESH_COST_ROW_COL_CNT)
        {
            for (int x = 0; x < gridSize.x; x += MESH_COST_ROW_COL_CNT)
            {
                int2 gridStart_mesh = new int2(x, y);
                int2 gridSize_mesh = math.min(MESH_COST_ROW_COL_CNT, gridSize - new int2(x, y));

                BuildCostMeshData(gridStart_mesh, gridSize_mesh, gridSize, tileSize, grid, costToMesh, out Mesh mesh);
                costMeshes_out.Add(mesh);
            }
        }

        DestroyMeshes(costToMesh.GetEnumerator());

        static void BuildWalkabilityMeshData(int2 gridStart_mesh, int2 gridSize_mesh, int2 gridSize, float tileSize,
            NativeArrayReadOnly<TileCost> costGrid, NativeArray<float3> verticies_out, NativeArray<int> indicies_out, NativeArray<float4> colors_out, 
            out int vertexCnt, out int indexCnt)
        {
            int vertIdx = 0;
            int indexIdx = 0;

            for(int y = 0; y < gridSize_mesh.y; y++)
            {
                for(int x = 0; x < gridSize_mesh.x; x++)
                {
                    int2 gridIdx_2d = gridStart_mesh + new int2(x, y);
                    int gridIdx_1d = gridIdx_2d.y * gridSize.x + gridIdx_2d.x;
                    TileCost cost = costGrid[gridIdx_1d];

                    if (cost.Equals(TileCost.MIN))
                        continue;

                    float4 color;

                    if (cost.Equals(TileCost.UNWALKABLE))
                        color = new float4(1, 0, 0, 1);
                    else
                    {
                        float t = (cost.Val - 2) / 255f;
                        float r = math.lerp(0.25f, 0.75f, t);
                        color = new float4(r, 0, 0, 1);
                    }

                    float2 bl_2d = (float2)gridIdx_2d * tileSize;

                    float3 bl = new float3(bl_2d.x, 0f, bl_2d.y);
                    float3 tl = bl + new float3(0, 0, tileSize);
                    float3 tr = bl + new float3(tileSize, 0, tileSize);
                    float3 br = bl + new float3(tileSize, 0, 0);

                    int idx_bl = vertIdx++;
                    int idx_tl = vertIdx++;
                    int idx_tr = vertIdx++;
                    int idx_br = vertIdx++;

                    verticies_out[idx_bl] = bl;
                    verticies_out[idx_tl] = tl;
                    verticies_out[idx_tr] = tr;
                    verticies_out[idx_br] = br;

                    colors_out[idx_bl] = color;
                    colors_out[idx_tl] = color;
                    colors_out[idx_tr] = color;
                    colors_out[idx_br] = color;

                    indicies_out[indexIdx++] = idx_bl;
                    indicies_out[indexIdx++] = idx_tl;
                    indicies_out[indexIdx++] = idx_br;
                    indicies_out[indexIdx++] = idx_tl;
                    indicies_out[indexIdx++] = idx_tr;
                    indicies_out[indexIdx++] = idx_br;
                }
            }

            vertexCnt = vertIdx;
            indexCnt = indexIdx;
        }
        static void SetMeshForEachCost(Dictionary<byte, Mesh> costToMesh)
        {
            for(int i = 0; i < 256; i++)
            {
                Mesh mesh = TextHelper.CreateMesh(i.ToString());
                mesh.RecalculateTangents();
                costToMesh.Add((byte)i, mesh);
            }
        }
        static void DestroyMeshes(Dictionary<byte, Mesh>.Enumerator costToMesh)
        {
            while (costToMesh.MoveNext())
            {
                Mesh.Destroy(costToMesh.Current.Value);
            }
        }
        static void BuildCostMeshData(int2 gridStart_mesh, int2 gridSize_mesh, int2 gridSize, float tileSize,
            NativeArrayReadOnly<TileCost> costGrid, Dictionary<byte, Mesh> costToMesh, out Mesh mesh_out)
        {
            CombineInstance[] combineInstances = new CombineInstance[gridSize_mesh.x * gridSize_mesh.y];

            int combineInstanceCnt = 0;

            for (int y = 0; y < gridSize_mesh.y; y++)
            {
                for (int x = 0; x < gridSize_mesh.x; x++)
                {
                    int2 gridIdx_2d = gridStart_mesh + new int2(x, y);
                    int gridIdx_1d = gridIdx_2d.y * gridSize.x + gridIdx_2d.x;
                    TileCost cost = costGrid[gridIdx_1d];
                    float2 tilePos_2d = (float2)gridIdx_2d * tileSize + tileSize / 2;
                    float3 tilePos_3d = new float3(tilePos_2d.x, 0f, tilePos_2d.y);

                    combineInstances[combineInstanceCnt++] = new CombineInstance
                    {
                        mesh = costToMesh[cost.Val],
                        transform = float4x4.TRS(tilePos_3d, Quaternion.Euler(90,0,0), 0.5f)
                    };
                }
            }

            mesh_out = new Mesh();
            mesh_out.CombineMeshes(combineInstances, true, true, false);
        }
    }
}