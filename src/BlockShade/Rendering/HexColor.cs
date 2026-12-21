using System.Globalization;
using System.Windows.Media;

namespace BlockShade.Rendering
{
    internal static class HexColor
    {
        /// <summary>
        /// Parses #RGB, #RGBA, #RRGGBB or #RRGGBBAA (alpha last, as in CSS and Blockman).
        /// The leading # is optional. Returns false for empty, "none", "transparent" or bad input.
        /// </summary>
        public static bool TryParse(string text, out Color color)
        {
            color = Colors.Transparent;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string s = text.Trim();
            if (s.StartsWith("#")) s = s.Substring(1);

            if (s.Length == 3 || s.Length == 4)
            {
                // Expand shorthand: "f80" -> "ff8800".
                var expanded = new System.Text.StringBuilder(s.Length * 2);
                foreach (char c in s) expanded.Append(c).Append(c);
                s = expanded.ToString();
            }

            if (s.Length != 6 && s.Length != 8) return false;
            if (!uint.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint v)) return false;

            if (s.Length == 6)
            {
                color = Color.FromArgb(0xFF, (byte)(v >> 16), (byte)(v >> 8), (byte)v);
            }
            else
            {
                color = Color.FromArgb((byte)v, (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8));
            }

            return color.A > 0;
        }
    }
}
