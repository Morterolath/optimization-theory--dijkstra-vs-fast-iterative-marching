using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using ManagedCollectionsExtended;

internal static class FieldGridVDbgMeshCreateProcedure
{
    internal static void Run(float2 gridStartPosition, int2 gridSize, float tileSize, ManagedList<Mesh> gridLinemeshes_out, out Mesh terrainMesh)
    {
        const int MESH_ROW_COL_CNT = 50;

        NativeArray<float3> verticies = new NativeArray<float3>((MESH_ROW_COL_CNT + 1) * 4, Allocator.Temp);
        NativeArray<int> indicies = new NativeArray<int>((MESH_ROW_COL_CNT + 1) * 4, Allocator.Temp);

        //CREATE TERRAIN MESH
        verticies[0] = 0;
        verticies[1] = new float3(0, 0, gridSize.y) * tileSize;
        verticies[2] = new float3(gridSize.x, 0, gridSize.y) * tileSize;
        verticies[3] = new float3(gridSize.x, 0, 0) * tileSize;
        indicies[0] = 0;
        indicies[1] = 1;
        indicies[2] = 3;
        indicies[3] = 1;
        indicies[4] = 2;
        indicies[5] = 3;
        terrainMesh = new Mesh();
        terrainMesh.SetVertices(verticies.GetSubArray(0, 4));
        terrainMesh.SetIndices(indicies.GetSubArray(0, 6), MeshTopology.Triangles, 0);
        terrainMesh.RecalculateNormals();
        terrainMesh.RecalculateTangents();

        //CREATE GRID LINE MESHES
        for (int y = 0; y < gridSize.y; y += MESH_ROW_COL_CNT)
        {
            for(int x = 0; x < gridSize.x; x+= MESH_ROW_COL_CNT)
            {
                int2 gridStart_mesh = new int2(x, y);
                int2 gridSize_mesh = math.min(MESH_ROW_COL_CNT, gridSize - new int2(x, y));

                BuildGridMeshData(gridStart_mesh, gridSize_mesh, tileSize, verticies, indicies, out int vertexCnt, out int indexCnt);

                Mesh mesh = new Mesh();
                mesh.SetVertices(verticies.GetSubArray(0, vertexCnt));
                mesh.SetIndices(indicies.GetSubArray(0, indexCnt), MeshTopology.Lines, 0);

                gridLinemeshes_out.Add(mesh);
            }
        }
    }
    static void BuildGridMeshData(int2 gridStart_mesh, int2 gridSize_mesh, float tileSize, 
        NativeArray<float3> verticies_out, NativeArray<int> indicies_out, out int vertexCnt, out int indexCnt)
    {
        float2 basePosition_2d = (float2)gridStart_mesh * tileSize;
        float3 basePosition_3d = new float3(basePosition_2d.x, 0f, basePosition_2d.y);

        int vertIdx = 0;
        int indexIdx = 0;

        for (int x = 0; x < gridSize_mesh.x + 1; x++)
        {
            float3 vertPos_l = basePosition_3d + new float3(x * tileSize, 0, 0);
            float3 vertPos_u = basePosition_3d + new float3(x * tileSize, 0, gridSize_mesh.y * tileSize);

            int vertIdx_l = vertIdx++;
            int vertIdx_u = vertIdx++;
            int indexIdx_1 = indexIdx++;
            int indexIdx_2 = indexIdx++;

            verticies_out[vertIdx_l] = vertPos_l;
            verticies_out[vertIdx_u] = vertPos_u;

            indicies_out[indexIdx_1] = vertIdx_l;
            indicies_out[indexIdx_2] = vertIdx_u;
        }

        for (int y = 0; y < gridSize_mesh.y + 1; y++)
        {
            float3 vertPos_l = basePosition_3d + new float3(0, 0, y * tileSize);
            float3 vertPos_r = basePosition_3d + new float3(gridSize_mesh.x * tileSize, 0, y * tileSize);

            int vertIdx_l = vertIdx++;
            int vertIdx_r = vertIdx++;
            int indexIdx_1 = indexIdx++;
            int indexIdx_2 = indexIdx++;

            verticies_out[vertIdx_l] = vertPos_l;
            verticies_out[vertIdx_r] = vertPos_r;

            indicies_out[indexIdx_1] = vertIdx_l;
            indicies_out[indexIdx_2] = vertIdx_r;
        }

        vertexCnt = vertIdx;
        indexCnt = indexIdx;
    }
}