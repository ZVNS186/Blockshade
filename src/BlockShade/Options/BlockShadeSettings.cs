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
            new DepthColors("#1E2632", "#2C3A4E"), // 1 blue
            new DepthColors("#1F2C27", "#2E4539"), // 2 green
            new DepthColors("#2E2A1D", "#4A432A"), // 3 amber
            new DepthColors("#2A2233", "#42344F"), // 4 purple
            new DepthColors("#301F27", "#4D2F3C"), // 5 pink
            new DepthColors("#1D2C2E", "#2B4548"), // 6 teal
            new DepthColors("#2E241C", "#4A3829"), // 7 orange
            new DepthColors("#22283A", "#343D5C"), // 8 indigo
            new DepthColors("#262E1C", "#3C4A2A"), // 9 lime
            new DepthColors("#301F1F", "#4D2F2F"), // 10 red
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
