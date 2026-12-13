using Assets.VisualDebugHelper.Internal;
using NativeCollectionsExtended;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace GraphicsHelper
{
    public static class TextHelper
    {
        public static Mesh CreateMesh(string text)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            int charCount = text.Length;

            Vector3[] vertBuffer = new Vector3[charCount * 4];
            int[] indexBuffer = new int[charCount * 2 * 3];
            Vector2[] uvBuffer = new Vector2[charCount * 4];

            float v_bl_x = 0f;
            float v_bl_y = 0f;
            for (int i = 0; i < charCount; i++)
            {
                char c = text[i];
                if (c == '\n')
                {
                    v_bl_y -= 1;
                    v_bl_x = 0;
                    continue;
                }
                int tableIndex = GlyphHelper.GetGlyphIndex((byte)c);
                GlyphData.Vertex glyph = GlyphHelperData.GLYPH_TABLE[tableIndex].Vert;
                float2 size = glyph.Size_Normalized;
                float2 hBearing = glyph.HorizontalBearing_Normalized;
                float hAdvance = glyph.HorizontalAdvance_Normalized;

                Vector3 bl = new Vector3(v_bl_x + hBearing.x, v_bl_y + hBearing.y - size.y, 0);
                Vector3 tl = bl + new Vector3(0, size.y, 0);
                Vector3 tr = bl + new Vector3(size.x, size.y, 0);
                Vector3 br = bl + new Vector3(size.x, 0, 0);

                vertBuffer[i * 4] = bl;
                vertBuffer[i * 4 + 1] = tl;
                vertBuffer[i * 4 + 2] = tr;
                vertBuffer[i * 4 + 3] = br;

                v_bl_x += hAdvance;
            }

            for (int i = 0; i < charCount; i++)
            {
                indexBuffer[i * 6] = i * 4;
                indexBuffer[i * 6 + 1] = i * 4 + 1;
                indexBuffer[i * 6 + 2] = i * 4 + 2;
                indexBuffer[i * 6 + 3] = i * 4;
                indexBuffer[i * 6 + 4] = i * 4 + 2;
                indexBuffer[i * 6 + 5] = i * 4 + 3;
            }

            for (int i = 0; i < charCount; i++)
            {
                char c = text[i];
                if (c == '\n')
                {
                    continue;
                }
                int tableIndex = GlyphHelper.GetGlyphIndex((byte)c);
                uvBuffer[i * 4] = GlyphHelperData.GLYPH_TABLE[tableIndex].Text.Bl_Normlized;
                uvBuffer[i * 4 + 1] = GlyphHelperData.GLYPH_TABLE[tableIndex].Text.Tl_Normlized;
                uvBuffer[i * 4 + 2] = GlyphHelperData.GLYPH_TABLE[tableIndex].Text.Tr_Normlized;
                uvBuffer[i * 4 + 3] = GlyphHelperData.GLYPH_TABLE[tableIndex].Text.Br_Normlized;
            }

            Mesh mesh = new Mesh();
            mesh.vertices = vertBuffer;
            mesh.triangles = indexBuffer;
            mesh.uv = uvBuffer;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
        public static void CreateMesh(string text, float4x4 transform, NativeList<float3> verticies_out, NativeList<int> indicies_out, NativeList<float2> uvs_out)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            int charCount = text.Length;

            int baseVertIdx = verticies_out.Length;
            int baseIndexIdx = indicies_out.Length;
            int baseUvIdx = uvs_out.Length;

            verticies_out.ResizeUninitialized(baseVertIdx + charCount * 4);
            indicies_out.ResizeUninitialized(baseIndexIdx + charCount * 2 * 3);
            uvs_out.ResizeUninitialized(baseUvIdx + charCount * 4);

            NativeSlice<float3> vertBuffer = verticies_out.AsArray().Slice(baseVertIdx, charCount * 4);
            NativeSlice<int> indexBuffer = indicies_out.AsArray().Slice(baseIndexIdx, charCount * 2 * 3);
            NativeSlice<float2> uvBuffer = uvs_out.AsArray().Slice(baseUvIdx, charCount * 4);

            NativeArrayReadOnly<GlyphData> GLYPH_TABLE = GlyphHelperData.GlyphDataNative;

            float v_bl_x = 0f;
            float v_bl_y = 0f;
            for (int i = 0; i < charCount; i++)
            {
                char c = text[i];
                if (c == '\n')
                {
                    v_bl_y -= 1;
                    v_bl_x = 0;
                    continue;
                }
                int tableIndex = GlyphHelper.GetGlyphIndex((byte)c);

                GlyphData.Vertex glyph = GLYPH_TABLE[tableIndex].Vert;
                float2 size = glyph.Size_Normalized;
                float2 hBearing = glyph.HorizontalBearing_Normalized;
                float hAdvance = glyph.HorizontalAdvance_Normalized;

                float3 bl = new float3(v_bl_x + hBearing.x, v_bl_y + hBearing.y - size.y, 0);
                float3 tl = bl + new float3(0, size.y, 0);
                float3 tr = bl + new float3(size.x, size.y, 0);
                float3 br = bl + new float3(size.x, 0, 0);

                float4 bl_transformed = math.mul(transform, new float4(bl, 1));
                float4 tl_transformed = math.mul(transform, new float4(tl, 1));
                float4 tr_transformed = math.mul(transform, new float4(tr, 1));
                float4 br_transformed = math.mul(transform, new float4(br, 1));

                vertBuffer[i * 4] = new float3(bl_transformed.x, bl_transformed.y, bl_transformed.z);
                vertBuffer[i * 4 + 1] = new float3(tl_transformed.x, tl_transformed.y, tl_transformed.z);
                vertBuffer[i * 4 + 2] = new float3(tr_transformed.x, tr_transformed.y, tr_transformed.z);
                vertBuffer[i * 4 + 3] = new float3(br_transformed.x, br_transformed.y, br_transformed.z);

                v_bl_x += hAdvance;
            }

            for (int i = 0; i < charCount; i++)
            {
                indexBuffer[i * 6] = baseVertIdx + i * 4;
                indexBuffer[i * 6 + 1] = baseVertIdx + i * 4 + 1;
                indexBuffer[i * 6 + 2] = baseVertIdx + i * 4 + 2;
                indexBuffer[i * 6 + 3] = baseVertIdx + i * 4;
                indexBuffer[i * 6 + 4] = baseVertIdx + i * 4 + 2;
                indexBuffer[i * 6 + 5] = baseVertIdx + i * 4 + 3;
            }

            for (int i = 0; i < charCount; i++)
            {
                char c = text[i];
                if (c == '\n')
                {
                    continue;
                }
                int tableIndex = GlyphHelper.GetGlyphIndex((byte)c);
                uvBuffer[i * 4] = GLYPH_TABLE[tableIndex].Text.Bl_Normlized;
                uvBuffer[i * 4 + 1] = GLYPH_TABLE[tableIndex].Text.Tl_Normlized;
                uvBuffer[i * 4 + 2] = GLYPH_TABLE[tableIndex].Text.Tr_Normlized;
                uvBuffer[i * 4 + 3] = GLYPH_TABLE[tableIndex].Text.Br_Normlized;
            }
        }
    }
}
