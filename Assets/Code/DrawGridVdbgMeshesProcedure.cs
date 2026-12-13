using Unity.Mathematics;
using UnityEngine;
using ManagedCollectionsExtended;

internal static class DrawGridVdbgMeshesProcedure
{
    internal static void Run(ManagedList<Mesh>.ReadOnlySpan gridLineMeshes, Mesh terrainMesh, Material gridLinesMat, Material terrainMat, float3 gridStartPos)
    {
        Matrix4x4 objToWorld = float4x4.TRS(gridStartPos, quaternion.identity, Vector3.one);

        RenderParams rp = new RenderParams(gridLinesMat);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        for(int i = 0; i < gridLineMeshes.Length; i++)
        {
            Graphics.RenderMesh(in rp, gridLineMeshes[i], 0, objToWorld);
        }

        rp = new RenderParams(terrainMat);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        Graphics.RenderMesh(in rp, terrainMesh, 0, objToWorld);
    }
}
