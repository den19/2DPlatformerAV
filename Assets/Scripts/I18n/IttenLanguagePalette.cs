using UnityEngine;

namespace Jumpalia2DVEA.I18n
{
    /// <summary>
    /// High-contrast Itten-inspired palette for language tiles.
    /// Neighbors in the language list use non-adjacent hues so tiles do not blur together.
    /// </summary>
    public static class IttenLanguagePalette
    {
        public static readonly Color ScreenBg = new Color(0.02f, 0.02f, 0.04f, 0.94f);

        // Interleaved 12-step Itten hues (degrees) so list neighbors are far on the wheel.
        static readonly float[] Hues =
        {
            15f,   // ru warm red-orange
            220f,  // en cold blue
            130f,  // uz green
            40f,   // tt yellow-orange
            280f,  // hy violet
            170f,  // ka cyan-green
            5f,    // ce red
            55f,   // zh yellow
            250f,  // vi blue-violet
            200f,  // ja azure
            25f,   // es-MX orange
            145f,  // pt green
            310f,  // it magenta
            75f,   // de yellow-green
            235f,  // fr blue
            350f,  // es crimson
            100f,  // uk chartreuse
            190f,  // be teal
            265f,  // el indigo
            45f,   // az gold
            320f,  // tr rose
            160f,  // xal seafoam
            0f,    // ady pure red
            210f,  // ro sky
            90f,   // pl lime
            300f,  // lt purple
            180f,  // et cyan
            60f,   // lv yellow
            330f,  // cs pink
            120f,  // pt-BR leaf
            270f,  // fa violet-blue
            30f,   // ar-EG amber
            150f,  // av mint
            240f,  // eo ultramarine
        };

        public struct TileColors
        {
            public Color Fill;
            public Color Accent;
            public Color Text;
            public Color Outline;
        }

        public static TileColors ForIndex(int paletteIndex)
        {
            int i = Mathf.Clamp(paletteIndex, 0, Hues.Length - 1);
            float hue = Hues[i] / 360f;
            var fill = Color.HSVToRGB(hue, 0.82f, 0.72f);
            // Complementary accent (Itten contrast of complements).
            var accent = Color.HSVToRGB(Mathf.Repeat(hue + 0.5f, 1f), 0.90f, 0.95f);
            float luminance = 0.2126f * fill.r + 0.7152f * fill.g + 0.0722f * fill.b;
            var text = luminance > 0.45f ? new Color(0.05f, 0.05f, 0.07f, 1f) : Color.white;
            var outline = Color.Lerp(accent, Color.white, 0.35f);
            return new TileColors
            {
                Fill = fill,
                Accent = accent,
                Text = text,
                Outline = outline
            };
        }
    }
}
