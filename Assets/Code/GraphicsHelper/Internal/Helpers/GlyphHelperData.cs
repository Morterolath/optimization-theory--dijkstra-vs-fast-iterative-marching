using NativeCollectionsExtended;
using System;
using Unity.Collections;
using Unity.Mathematics;

namespace Assets.VisualDebugHelper.Internal
{
    internal static class GlyphHelperData
    {
        static NativeArray<GlyphData> _glyphTableNative;

        internal static NativeArrayReadOnly<GlyphData> GlyphDataNative
        {
            get
            {
                if (!_glyphTableNative.IsCreated)
                {
                    ReadOnlySpan<GlyphData> glyphTable = GLYPH_TABLE;
                    _glyphTableNative = new NativeArray<GlyphData>(glyphTable.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                    glyphTable.CopyTo(_glyphTableNative.AsSpan());
                }

                return new NativeArrayReadOnly<GlyphData>(_glyphTableNative);
            }
        }
        internal static ReadOnlySpan<GlyphData> GLYPH_TABLE => new GlyphData[]
        {
        GLYPH_SPACE, GLYPH_EXCLAMATION_MARK, GLYPH_QUOTATION_MARK, GLYPH_NUMBER_SIGN, GLYPH_DOLLAR_SIGN, GLYPH_PERCENT_SIGN, GLYPH_AMPERSAND,
        GLYPH_APOSTROPHE, GLYPH_LEFT_PARANTHESIS, GLYPH_RIGHT_PARANTHESIS, GLYPH_ASTERISK, GLYPH_PLUS_SIGN, GLYPH_COMMA, GLYPH_HYPHEN, GLYPH_PERIOD, GLYPH_SLASH,

        GLYPH_0, GLYPH_1, GLYPH_2, GLYPH_3, GLYPH_4, GLYPH_5, GLYPH_6, GLYPH_7, GLYPH_8, GLYPH_9,

        GLYPH_COLON, GLYPH_SEMICOLON, GLYPH_LESS_THAN, GLYPH_EQUALS_TO, GLYPH_GREATER_THAN, GLYPH_QUESTION_MARK, GLYPH_AT_SIGN,

        GLYPH_A, GLYPH_B, GLYPH_C, GLYPH_D, GLYPH_E, GLYPH_F, GLYPH_G, GLYPH_H, GLYPH_I, GLYPH_J, GLYPH_K, GLYPH_L, GLYPH_M, GLYPH_N, GLYPH_O,
        GLYPH_P, GLYPH_Q, GLYPH_R, GLYPH_S, GLYPH_T, GLYPH_U, GLYPH_V, GLYPH_W, GLYPH_X, GLYPH_Y, GLYPH_Z,

        GLYPH_LEFT_SQUARE_BRACKET, GLYPH_BACKSLASH, GLYPH_RIGHT_SQUARE_BRACKET, GLYPH_CARET, GLYPH_UNDERSCORE, GLYPH_GRAVE_ACCENT,

        GLYPH_a, GLYPH_b, GLYPH_c, GLYPH_d, GLYPH_e,GLYPH_f, GLYPH_g, GLYPH_h, GLYPH_i, GLYPH_j, GLYPH_k, GLYPH_l, GLYPH_m, GLYPH_n,
        GLYPH_o, GLYPH_p, GLYPH_q, GLYPH_r, GLYPH_s, GLYPH_t, GLYPH_u, GLYPH_v, GLYPH_w, GLYPH_x, GLYPH_y, GLYPH_z,

        GLYPH_LEFT_CURLY_BRACE, GLYPH_VERTICAL_BAR, GLYPH_RIGHT_CURLY_BRACE, GLYPH_TILDE
            };
        internal const int TABLE_ASCII_START = 32;
        internal const int TABLE_ASCII_END = 126;
        internal const float AtlasSize_XY = 1024;

        internal static readonly GlyphData GLYPH_SPACE = new GlyphData(new float2(0, 0), new float2(0, 0), new float2(0, 0), 24);
        internal static readonly GlyphData GLYPH_EXCLAMATION_MARK = new GlyphData(new float2(555, 816), new float2(9, 59), new float2(9, 59), 28);
        internal static readonly GlyphData GLYPH_QUOTATION_MARK = new GlyphData(new float2(775, 922), new float2(25, 19), new float2(3, 59), 31);
        internal static readonly GlyphData GLYPH_NUMBER_SIGN = new GlyphData(new float2(471, 170), new float2(48, 59), new float2(0, 59), 48);
        internal static readonly GlyphData GLYPH_DOLLAR_SIGN = new GlyphData(new float2(161, 212), new float2(47, 70), new float2(0, 64), 48);
        internal static readonly GlyphData GLYPH_PERCENT_SIGN = new GlyphData(new float2(409, 10), new float2(70, 61), new float2(3, 60), 76);
        internal static readonly GlyphData GLYPH_AMPERSAND = new GlyphData(new float2(437, 90), new float2(53, 61), new float2(3, 60), 57);
        internal static readonly GlyphData GLYPH_APOSTROPHE = new GlyphData(new float2(975, 961), new float2(8, 19), new float2(4, 59), 16);
        internal static readonly GlyphData GLYPH_LEFT_PARANTHESIS = new GlyphData(new float2(146, 673), new float2(24, 80), new float2(5, 62), 29);
        internal static readonly GlyphData GLYPH_RIGHT_PARANTHESIS = new GlyphData(new float2(189, 671), new float2(24, 80), new float2(0, 62), 29);
        internal static readonly GlyphData GLYPH_ASTERISK = new GlyphData(new float2(495, 984), new float2(31, 30), new float2(1, 59), 33);
        internal static readonly GlyphData GLYPH_PLUS_SIGN = new GlyphData(new float2(972, 330), new float2(42, 43), new float2(4, 50), 50);
        internal static readonly GlyphData GLYPH_COMMA = new GlyphData(new float2(583, 992), new float2(10, 20), new float2(7, 9), 24);
        internal static readonly GlyphData GLYPH_HYPHEN = new GlyphData(new float2(399, 925), new float2(23, 7), new float2(3, 26), 29);
        internal static readonly GlyphData GLYPH_PERIOD = new GlyphData(new float2(657, 958), new float2(10, 9), new float2(7, 9), 24);
        internal static readonly GlyphData GLYPH_SLASH = new GlyphData(new float2(695, 409), new float2(24, 63), new float2(0, 62), 24);

        internal static readonly GlyphData GLYPH_0 = new GlyphData(new float2(532, 249), new float2(42, 61), new float2(3, 60), 48);
        internal static readonly GlyphData GLYPH_1 = new GlyphData(new float2(915, 501), new float2(38, 59), new float2(6, 59), 48);
        internal static readonly GlyphData GLYPH_2 = new GlyphData(new float2(596, 329), new float2(40, 60), new float2(4, 60), 48);
        internal static readonly GlyphData GLYPH_3 = new GlyphData(new float2(417, 503), new float2(42, 61), new float2(3, 60), 48);
        internal static readonly GlyphData GLYPH_4 = new GlyphData(new float2(725, 252), new float2(45, 59), new float2(1, 59), 48);
        internal static readonly GlyphData GLYPH_5 = new GlyphData(new float2(724, 330), new float2(42, 60), new float2(3, 59), 48);
        internal static readonly GlyphData GLYPH_6 = new GlyphData(new float2(912, 262), new float2(41, 61), new float2(4, 60), 48);
        internal static readonly GlyphData GLYPH_7 = new GlyphData(new float2(438, 830), new float2(40, 59), new float2(4, 59), 48);
        internal static readonly GlyphData GLYPH_8 = new GlyphData(new float2(733, 648), new float2(42, 61), new float2(3, 60), 48);
        internal static readonly GlyphData GLYPH_9 = new GlyphData(new float2(856, 484), new float2(40, 61), new float2(4, 60), 48);

        internal static readonly GlyphData GLYPH_COLON = new GlyphData(new float2(897, 819), new float2(10, 45), new float2(7, 45), 24);
        internal static readonly GlyphData GLYPH_SEMICOLON = new GlyphData(new float2(429, 287), new float2(10, 57), new float2(7, 45), 24);
        internal static readonly GlyphData GLYPH_LESS_THAN = new GlyphData(new float2(846, 341), new float2(42, 43), new float2(4, 50), 50);
        internal static readonly GlyphData GLYPH_EQUALS_TO = new GlyphData(new float2(227, 281), new float2(42, 29), new float2(4, 42), 50);
        internal static readonly GlyphData GLYPH_GREATER_THAN = new GlyphData(new float2(972, 392), new float2(42, 43), new float2(4, 50), 50);
        internal static readonly GlyphData GLYPH_QUESTION_MARK = new GlyphData(new float2(733, 728), new float2(42, 60), new float2(3, 60), 48);
        internal static readonly GlyphData GLYPH_AT_SIGN = new GlyphData(new float2(10, 10), new float2(74, 74), new float2(6, 62), 87);

        internal static readonly GlyphData GLYPH_A = new GlyphData(new float2(828, 103), new float2(57, 59), new float2(0, 59), 57);
        internal static readonly GlyphData GLYPH_B = new GlyphData(new float2(542, 486), new float2(46, 59), new float2(7, 59), 57);
        internal static readonly GlyphData GLYPH_C = new GlyphData(new float2(509, 88), new float2(55, 61), new float2(4, 60), 62);
        internal static readonly GlyphData GLYPH_D = new GlyphData(new float2(655, 252), new float2(51, 59), new float2(7, 59), 62);
        internal static readonly GlyphData GLYPH_E = new GlyphData(new float2(629, 409), new float2(47, 59), new float2(7, 59), 57);
        internal static readonly GlyphData GLYPH_F = new GlyphData(new float2(789, 259), new float2(43, 59), new float2(7, 59), 53);
        internal static readonly GlyphData GLYPH_G = new GlyphData(new float2(904, 103), new float2(57, 61), new float2(4, 60), 67);
        internal static readonly GlyphData GLYPH_H = new GlyphData(new float2(495, 407), new float2(48, 59), new float2(7, 59), 62);
        internal static readonly GlyphData GLYPH_I = new GlyphData(new float2(552, 919), new float2(9, 59), new float2(7, 59), 24);
        internal static readonly GlyphData GLYPH_J = new GlyphData(new float2(797, 569), new float2(36, 60), new float2(1, 59), 43);
        internal static readonly GlyphData GLYPH_K = new GlyphData(new float2(458, 326), new float2(50, 59), new float2(7, 59), 57);
        internal static readonly GlyphData GLYPH_L = new GlyphData(new float2(497, 816), new float2(39, 59), new float2(7, 59), 48);
        internal static readonly GlyphData GLYPH_M = new GlyphData(new float2(97, 955), new float2(59, 59), new float2(6, 59), 71);
        internal static readonly GlyphData GLYPH_N = new GlyphData(new float2(562, 408), new float2(48, 59), new float2(7, 59), 62);
        internal static readonly GlyphData GLYPH_O = new GlyphData(new float2(583, 89), new float2(59, 61), new float2(4, 60), 67);
        internal static readonly GlyphData GLYPH_P = new GlyphData(new float2(669, 491), new float2(46, 59), new float2(7, 59), 57);
        internal static readonly GlyphData GLYPH_Q = new GlyphData(new float2(10, 103), new float2(59, 76), new float2(4, 60), 67);
        internal static readonly GlyphData GLYPH_R = new GlyphData(new float2(461, 248), new float2(52, 59), new float2(7, 59), 62);
        internal static readonly GlyphData GLYPH_S = new GlyphData(new float2(288, 273), new float2(51, 61), new float2(3, 60), 57);
        internal static readonly GlyphData GLYPH_T = new GlyphData(new float2(527, 329), new float2(50, 59), new float2(1, 59), 52);
        internal static readonly GlyphData GLYPH_U = new GlyphData(new float2(655, 330), new float2(50, 60), new float2(6, 59), 62);
        internal static readonly GlyphData GLYPH_V = new GlyphData(new float2(273, 195), new float2(57, 59), new float2(0, 59), 57);
        internal static readonly GlyphData GLYPH_W = new GlyphData(new float2(103, 10), new float2(85, 59), new float2(0, 59), 85);
        internal static readonly GlyphData GLYPH_X = new GlyphData(new float2(175, 955), new float2(56, 59), new float2(1, 59), 58);
        internal static readonly GlyphData GLYPH_Y = new GlyphData(new float2(582, 169), new float2(54, 59), new float2(1, 59), 56);
        internal static readonly GlyphData GLYPH_Z = new GlyphData(new float2(427, 404), new float2(49, 59), new float2(2, 59), 53);

        internal static readonly GlyphData GLYPH_LEFT_SQUARE_BRACKET = new GlyphData(new float2(232, 671), new float2(18, 80), new float2(6, 62), 24);
        internal static readonly GlyphData GLYPH_BACKSLASH = new GlyphData(new float2(375, 951), new float2(24, 63), new float2(0, 62), 24);
        internal static readonly GlyphData GLYPH_RIGHT_SQUARE_BRACKET = new GlyphData(new float2(223, 393), new float2(18, 80), new float2(0, 62), 24);
        internal static readonly GlyphData GLYPH_CARET = new GlyphData(new float2(630, 870), new float2(38, 31), new float2(0, 59), 38);
        internal static readonly GlyphData GLYPH_UNDERSCORE = new GlyphData(new float2(497, 894), new float2(51, 6), new float2(-2, -12), 48);
        internal static readonly GlyphData GLYPH_GRAVE_ACCENT = new GlyphData(new float2(456, 997), new float2(19, 13), new float2(4, 63), 29);

        internal static readonly GlyphData GLYPH_a = new GlyphData(new float2(669, 648), new float2(45, 47), new float2(3, 46), 48);
        internal static readonly GlyphData GLYPH_b = new GlyphData(new float2(738, 409), new float2(40, 63), new float2(5, 62), 48);
        internal static readonly GlyphData GLYPH_c = new GlyphData(new float2(908, 579), new float2(38, 47), new float2(3, 46), 43);
        internal static readonly GlyphData GLYPH_d = new GlyphData(new float2(797, 403), new float2(40, 63), new float2(3, 62), 48);
        internal static readonly GlyphData GLYPH_e = new GlyphData(new float2(785, 337), new float2(42, 47), new float2(3, 46), 48);
        internal static readonly GlyphData GLYPH_f = new GlyphData(new float2(538, 168), new float2(25, 62), new float2(1, 62), 25);
        internal static readonly GlyphData GLYPH_g = new GlyphData(new float2(86, 872), new float2(40, 64), new float2(3, 46), 48);
        internal static readonly GlyphData GLYPH_h = new GlyphData(new float2(430, 666), new float2(38, 62), new float2(5, 62), 48);
        internal static readonly GlyphData GLYPH_i = new GlyphData(new float2(852, 567), new float2(9, 62), new float2(5, 62), 19);
        internal static readonly GlyphData GLYPH_j = new GlyphData(new float2(145, 773), new float2(17, 80), new float2(-3, 62), 20);
        internal static readonly GlyphData GLYPH_k = new GlyphData(new float2(856, 403), new float2(40, 62), new float2(5, 62), 44);
        internal static readonly GlyphData GLYPH_l = new GlyphData(new float2(880, 564), new float2(9, 62), new float2(5, 62), 19);
        internal static readonly GlyphData GLYPH_m = new GlyphData(new float2(378, 222), new float2(64, 46), new float2(5, 46), 74);
        internal static readonly GlyphData GLYPH_n = new GlyphData(new float2(630, 805), new float2(38, 46), new float2(5, 46), 48);
        internal static readonly GlyphData GLYPH_o = new GlyphData(new float2(972, 264), new float2(42, 47), new float2(3, 46), 48);
        internal static readonly GlyphData GLYPH_p = new GlyphData(new float2(145, 872), new float2(40, 64), new float2(5, 46), 48);
        internal static readonly GlyphData GLYPH_q = new GlyphData(new float2(329, 666), new float2(40, 64), new float2(3, 46), 48);
        internal static readonly GlyphData GLYPH_r = new GlyphData(new float2(926, 816), new float2(23, 46), new float2(5, 46), 29);
        internal static readonly GlyphData GLYPH_s = new GlyphData(new float2(956, 740), new float2(38, 47), new float2(2, 46), 43);
        internal static readonly GlyphData GLYPH_t = new GlyphData(new float2(388, 672), new float2(23, 56), new float2(1, 55), 24);
        internal static readonly GlyphData GLYPH_u = new GlyphData(new float2(495, 919), new float2(38, 46), new float2(5, 45), 48);
        internal static readonly GlyphData GLYPH_v = new GlyphData(new float2(226, 329), new float2(43, 45), new float2(0, 45), 43);
        internal static readonly GlyphData GLYPH_w = new GlyphData(new float2(655, 188), new float2(63, 45), new float2(-1, 45), 61);
        internal static readonly GlyphData GLYPH_x = new GlyphData(new float2(737, 188), new float2(43, 45), new float2(0, 45), 43);
        internal static readonly GlyphData GLYPH_y = new GlyphData(new float2(609, 640), new float2(41, 63), new float2(0, 45), 41);
        internal static readonly GlyphData GLYPH_z = new GlyphData(new float2(968, 806), new float2(35, 45), new float2(3, 45), 42);

        internal static readonly GlyphData GLYPH_LEFT_CURLY_BRACE = new GlyphData(new float2(164, 113), new float2(27, 80), new float2(1, 62), 29);
        internal static readonly GlyphData GLYPH_VERTICAL_BAR = new GlyphData(new float2(181, 772), new float2(8, 80), new float2(7, 62), 22);
        internal static readonly GlyphData GLYPH_RIGHT_CURLY_BRACE = new GlyphData(new float2(227, 182), new float2(27, 80), new float2(1, 62), 29);
        internal static readonly GlyphData GLYPH_TILDE = new GlyphData(new float2(333, 832), new float2(44, 11), new float2(3, 34), 50);
    }
    internal static class GlyphHelper
    {
        internal static int GetGlyphIndex(byte characterInAcii)
        {
            return characterInAcii - GlyphHelperData.TABLE_ASCII_START;
        }
    }
    internal struct GlyphData
    {
        internal struct Texture
        {
            internal float2 Pos_Pixel;
            internal float2 Size_Pixel;
            internal float2 Bl_Pixel;
            internal float2 Tl_Pixel;
            internal float2 Tr_Pixel;
            internal float2 Br_Pixel;
            internal float2 Bl_Normlized;
            internal float2 Tl_Normlized;
            internal float2 Tr_Normlized;
            internal float2 Br_Normlized;

            internal Texture(float2 posInPixel, float2 sizeInPixel)
            {
                Pos_Pixel = posInPixel;
                Size_Pixel = sizeInPixel;
                Bl_Pixel = Pos_Pixel + new float2(0, 0);
                Tl_Pixel = Pos_Pixel + new float2(0, Size_Pixel.y);
                Tr_Pixel = Pos_Pixel + new float2(Size_Pixel.x, Size_Pixel.y);
                Br_Pixel = Pos_Pixel + new float2(Size_Pixel.x, 0);
                Bl_Normlized = Bl_Pixel / GlyphHelperData.AtlasSize_XY;
                Tl_Normlized = Tl_Pixel / GlyphHelperData.AtlasSize_XY;
                Tr_Normlized = Tr_Pixel / GlyphHelperData.AtlasSize_XY;
                Br_Normlized = Br_Pixel / GlyphHelperData.AtlasSize_XY;
            }
        }
        internal struct Vertex
        {
            internal float2 Size;
            internal float2 Size_Normalized;
            internal float2 HorizontalBearing;
            internal float2 HorizontalBearing_Normalized;
            internal float HorizontalAdvance;
            internal float HorizontalAdvance_Normalized;

            internal Vertex(float2 size, float2 horizontalBearing, float horizontalAdvance)
            {
                HorizontalBearing = horizontalBearing;
                HorizontalBearing_Normalized = horizontalBearing / 100;
                HorizontalAdvance = horizontalAdvance;
                HorizontalAdvance_Normalized = horizontalAdvance / 100;
                Size = size;
                Size_Normalized = size / 100;
            }
        }
        internal Texture Text;
        internal Vertex Vert;

        internal GlyphData(float2 pos, float2 size, float2 horizontalBearing, float horizontalAdvance)
        {
            Text = new Texture(pos, size);
            Vert = new Vertex(size, horizontalBearing, horizontalAdvance);
        }
    }
}
