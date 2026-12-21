using System;
using System.Collections.Generic;

namespace BlockShade.Options
{
    public enum RightEdgeMode
    {
        /// <summary>Each box ends just after the longest line it contains.</summary>
        FitContent,

        /// <summary>Every box stretches to the right-hand edge of the editor.</summary>
        EditorEdge,
    }

    /// <summary>One nesting level's colours, as the user typed them (hex strings).</summary>
    public sealed class DepthColors
    {
        public DepthColors(string background, string border)
        {
            Background = background;
            Border = border;
        }

        public string Background { get; }
        public string Border { get; }
    }

    /// <summary>
    /// A snapshot of the user's settings. The options page publishes a new one whenever the
    /// user presses OK, and every open editor redraws with it.
    /// </summary>
    public sealed class BlockShadeSettings
    {
        public const int DepthCount = 10;

        public bool Enabled { get; set; } = true;
        public bool IncludeParentheses { get; set; } = true;
        public bool IncludeSquareBrackets { get; set; } = true;
        public RightEdgeMode RightEdge { get; set; } = RightEdgeMode.FitContent;
        public double CornerRadius { get; set; } = 3;
        public double BorderThickness { get; set; } = 1;

        /// <summary>Colours for depth 1 (outermost) to depth 10. Deeper levels start over at depth 1.</summary>
        public IReadOnlyList<DepthColors> Depths { get; set; } = DefaultDepths;

        public static readonly IReadOnlyList<DepthColors> DefaultDepths = new[]
        {
            new DepthColors("#4C8DFF1F", "#4C8DFF66"), // 1 blue
            new DepthColors("#3CCB7F1F", "#3CCB7F66"), // 2 green
            new DepthColors("#F5B83D1F", "#F5B83D66"), // 3 amber
            new DepthColors("#B47CFF1F", "#B47CFF66"), // 4 purple
            new DepthColors("#FF6B9A1F", "#FF6B9A66"), // 5 pink
            new DepthColors("#2EC4C41F", "#2EC4C466"), // 6 teal
            new DepthColors("#FF8A3D1F", "#FF8A3D66"), // 7 orange
            new DepthColors("#6B7BFF1F", "#6B7BFF66"), // 8 indigo
            new DepthColors("#9ACD321F", "#9ACD3266"), // 9 lime
            new DepthColors("#FF5C5C1F", "#FF5C5C66"), // 10 red
        };

        private static BlockShadeSettings _current = new BlockShadeSettings();

        public static BlockShadeSettings Current => _current;

        /// <summary>Raised on the UI thread after <see cref="Current"/> changes.</summary>
        public static event EventHandler Changed;

        public static void Publish(BlockShadeSettings settings)
        {
            _current = settings ?? new BlockShadeSettings();
            Changed?.Invoke(null, EventArgs.Empty);
        }
    }
}
