using ManagedCollectionsExtended;
using UnityEngine;

namespace GraphicsHelper
{
    internal struct UnlitDecalRenderingData
    {
        internal struct Decal_AAB
        {
            internal ManagedList<Material> Materials;
            internal ManagedList<Matrix4x4> LocalToWorldTransforms;
            internal Mesh Mesh;
            internal Decal_AAB(int dummy)
            {
                Materials = new ManagedList<Material>();
                LocalToWorldTransforms = new ManagedList<Matrix4x4>();
                Mesh = CreateDecalMeshAxisAligned();
            }
            internal void AddDecal(Material mat, Matrix4x4 tr)
            {
                Materials.Add(mat);
                LocalToWorldTransforms.Add(tr);
            }
            internal void Clear()
            {
                Materials.Clear();
                LocalToWorldTransforms.Clear();
            }
        }
        internal struct DecalSDF_AAB
        {
            internal ManagedList<Material> Materials;
            internal ManagedList<Matrix4x4> LocalToWorldTransforms;
            internal Mesh Mesh;
            internal DecalSDF_AAB(int dummy)
            {
                Materials = new ManagedList<Material>();
                LocalToWorldTransforms = new ManagedList<Matrix4x4>();
                Mesh = CreateDecalMeshAxisAligned();
            }
            internal void AddDecal(Material mat, Matrix4x4 tr)
            {
                Materials.Add(mat);
                LocalToWorldTransforms.Add(tr);
            }
            internal void Clear()
            {
                Materials.Clear();
                LocalToWorldTransforms.Clear();
            }
        }
        internal struct Receiver
        {
            internal ManagedList<Mesh> Meshes;
            internal ManagedList<Matrix4x4> LocalToWorldTransforms;
            internal Material Material;
            internal Receiver(int dummy)
            {
                Meshes = new ManagedList<Mesh>();
                LocalToWorldTransforms = new ManagedList<Matrix4x4>();
                Material = CreateReceiverMaterial();
            }
            internal void AddReceiver(Mesh mesh, Matrix4x4 tr)
            {
                Meshes.Add(mesh);
                LocalToWorldTransforms.Add(tr);
            }
            internal void Clear()
            {
                Meshes.Clear();
                LocalToWorldTransforms.Clear();
            }
        }

        internal Decal_AAB DecalData;
        internal DecalSDF_AAB DecalSdfData;
        internal Receiver DecalReceiverData;
        internal UnlitDecalRenderingData(int dummy)
        {
            DecalData = new Decal_AAB(0);
            DecalSdfData = new DecalSDF_AAB(0);
            DecalReceiverData = new Receiver(0);
        }

        internal static Material CreateReceiverMaterial()
        {
            Material mat = MaterialHelper.CreateDecalReceiverMaterial();
            return mat;
        }
        static Mesh CreateDecalMeshAxisAligned()
        {
            const int LBL = 0;
            const int LFL = 1;
            const int LFR = 2;
            const int LBR = 3;

            const int UBL = 4;
            const int UFL = 5;
            const int UFR = 6;
            const int UBR = 7;


            Vector3[] verts = new Vector3[8];
            verts[LBL] = new Vector3(-0.5f, -0.5f, -0.5f);
            verts[LFL] = new Vector3(-0.5f, -0.5f, 0.5f);
            verts[LBR] = new Vector3(0.5f, -0.5f, -0.5f);
            verts[LFR] = new Vector3(0.5f, -0.5f, 0.5f);
            verts[UBL] = new Vector3(-0.5f, 0.5f, -0.5f);
            verts[UFL] = new Vector3(-0.5f, 0.5f, 0.5f);
            verts[UBR] = new Vector3(0.5f, 0.5f, -0.5f);
            verts[UFR] = new Vector3(0.5f, 0.5f, 0.5f);

            int[] trigs = new int[]
            {
                UBL, UFL, UFR, UBL, UFR, UBR,
                LBL, LFL, LFR, LBL, LFR, LBR,
                LBL, UBL, UBR, LBL, UBR, LBR,
                LFL, UFL, UBL, LFL, UBL, LBL,
                LFR, UFR, UFL, LFR, UFL, LFL,
                LBR, UBR, UFR, LBR, UFR, LFR,
            };

            Mesh mesh = new Mesh();
            mesh.vertices = verts;
            mesh.triangles = trigs;
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();

            return mesh;
        }
    }
}