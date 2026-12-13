using ManagedCollectionsExtended;
using NativeCollectionsExtended;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

internal class FlowFieldVisualDebugger
{
    ManagedList<Mesh> _meshes;
    internal uint _lastUpdatedFFVersion;
    internal FlowFieldVisualDebugger()
    {
        _meshes = new ManagedList<Mesh>();
        _lastUpdatedFFVersion = 0;
    }
    internal void Run(uint ffVersion, float3 gridStartPos, int2 gridSize, float tileSize, NativeArrayReadOnly<float2> flowField, Material material)
    {
        if (_lastUpdatedFFVersion != ffVersion)
            BuildMeshes(gridSize, tileSize, flowField, _meshes);
        _lastUpdatedFFVersion = ffVersion;

        float4x4 objToWorld = float4x4.TRS(gridStartPos + new float3(0, 0.1f, 0), quaternion.identity, 1);

        RenderParams rp = new RenderParams(material);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        for (int i = 0; i < _meshes.Length; i++)
            Graphics.RenderMesh(in rp, _meshes[i], 0, objToWorld);
    }
    static void BuildMeshes(int2 gridSize, float tileSize, NativeArrayReadOnly<float2> flowField, ManagedList<Mesh> meshes_out)
    {
        for (int i = 0; i < meshes_out.Length; i++)
            Mesh.Destroy(meshes_out[i]);

        meshes_out.Clear();

        const int MESH_ROW_COL_CNT = 50;

        NativeArray<float3> verticies = new NativeArray<float3>(MESH_ROW_COL_CNT * MESH_ROW_COL_CNT * 6, Allocator.Temp);
        NativeArray<int> indicies = new NativeArray<int>(MESH_ROW_COL_CNT * MESH_ROW_COL_CNT * 10, Allocator.Temp);

        //CREATE GRID LINE MESHES
        for (int y = 0; y < gridSize.y; y += MESH_ROW_COL_CNT)
        {
            for (int x = 0; x < gridSize.x; x += MESH_ROW_COL_CNT)
            {
                int2 gridStart_mesh = new int2(x, y);
                int2 gridSize_mesh = math.min(MESH_ROW_COL_CNT, gridSize - new int2(x, y));

                BuildMeshForSegment(gridStart_mesh, gridSize_mesh, gridSize, tileSize, flowField, verticies, indicies, out int vertexCnt, out int indexCnt);

                Mesh mesh = new Mesh();
                mesh.SetVertices(verticies.GetSubArray(0, vertexCnt));
                mesh.SetIndices(indicies.GetSubArray(0, indexCnt), MeshTopology.Lines, 0);

                meshes_out.Add(mesh);
            }
        }
    }
    static void BuildMeshForSegment(int2 gridStart_mesh, int2 gridSize_mesh, int2 gridSize, float tileSize, NativeArrayReadOnly<float2> flowField,
        NativeArray<float3> verticies_out, NativeArray<int> indicies_out, out int vertexCnt, out int indexCnt)
    {
        float2 basePosition_2d = (float2)gridStart_mesh * tileSize;
        float3 basePosition_3d = new float3(basePosition_2d.x, 0f, basePosition_2d.y);

        int vertIdx = 0;
        int indexIdx = 0;

        for(int y = 0; y < gridSize_mesh.y; y++)
        {
            for(int x = 0; x < gridSize_mesh.x; x++)
            {
                int2 index2d = gridStart_mesh + new int2(x, y);
                int index1d = index2d.y * gridSize.x + index2d.x;
                float2 tileCenter = (float2)index2d * tileSize + tileSize / 2;

                float2 bl = tileCenter + new float2(-tileSize * 0.1f, -tileSize * 0.1f);
                float2 tl = tileCenter + new float2(-tileSize * 0.1f, tileSize * 0.1f);
                float2 tr = tileCenter + new float2(tileSize * 0.1f, tileSize * 0.1f);
                float2 br = tileCenter + new float2(tileSize * 0.1f, -tileSize * 0.1f);

                float2 start = tileCenter;
                float2 end = tileCenter + flowField[index1d] * 0.4f;

                int idx_bl = vertIdx++;
                int idx_tl = vertIdx++;
                int idx_tr = vertIdx++;
                int idx_br = vertIdx++;
                int idx_start = vertIdx++;
                int idx_end = vertIdx++;

                verticies_out[idx_bl] = new float3(bl.x, 0f, bl.y);
                verticies_out[idx_tl] = new float3(tl.x, 0f, tl.y);
                verticies_out[idx_tr] = new float3(tr.x, 0f, tr.y);
                verticies_out[idx_br] = new float3(br.x, 0f, br.y);
                verticies_out[idx_start] = new float3(start.x, 0f, start.y);
                verticies_out[idx_end] = new float3(end.x, 0f, end.y);

                indicies_out[indexIdx++] = idx_bl;
                indicies_out[indexIdx++] = idx_tl;
                indicies_out[indexIdx++] = idx_tl;
                indicies_out[indexIdx++] = idx_tr;
                indicies_out[indexIdx++] = idx_tr;
                indicies_out[indexIdx++] = idx_br;
                indicies_out[indexIdx++] = idx_br;
                indicies_out[indexIdx++] = idx_bl;
                indicies_out[indexIdx++] = idx_start;
                indicies_out[indexIdx++] = idx_end;
            }
        }

        vertexCnt = vertIdx;
        indexCnt = indexIdx;
    }
}
