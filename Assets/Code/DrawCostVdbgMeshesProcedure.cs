using Unity.Mathematics;
using UnityEngine;
using ManagedCollectionsExtended;

internal static class DrawCostVdbgMeshesProcedure
{
    internal static void Run(float3 gridStartPosition, ManagedList<Mesh>.ReadOnlySpan costMeshes, Material costMaterial)
    {
        Matrix4x4 objToWorld = float4x4.TRS(gridStartPosition, quaternion.identity, 1);

        RenderParams rp = new RenderParams(costMaterial);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        for (int i = 0; i < costMeshes.Length; i++)
            Graphics.RenderMesh(in rp, costMeshes[i], 0, objToWorld);
    }
}

internal static class DrawWalkabilityVdbgMeshesProcedure
{
    internal static void Run(float3 gridStartPosition, ManagedList<Mesh>.ReadOnlySpan unwalkabilityMeshes, 
        Material unwalkabilityMaterial)
    {
        Matrix4x4 objToWorld = float4x4.TRS(gridStartPosition, quaternion.identity, 1);

        RenderParams rp = new RenderParams(unwalkabilityMaterial);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        for (int i = 0; i < unwalkabilityMeshes.Length; i++)
            Graphics.RenderMesh(in rp, unwalkabilityMeshes[i], 0, objToWorld);
    }
}