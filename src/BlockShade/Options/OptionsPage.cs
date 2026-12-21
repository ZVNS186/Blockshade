// The per-depth colour properties in this file follow one pattern; keep them in step with
// BlockShadeSettings.DefaultDepths when changing a default.
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell;

namespace BlockShade.Options
{
    /// <summary>Tools &gt; Options &gt; BlockShade &gt; General.</summary>
    [Guid("6B1C5D0E-2F0A-4C55-9C34-7E0F4B9A21D3")]
    [ComVisible(true)]
    public sealed class OptionsPage : DialogPage
    {
        [Category("General")]
        [DisplayName("Enabled")]
        [Description("Shade nested code blocks in the editor.")]
        [DefaultValue(true)]
        public bool Enabled { get; set; } = true;

        [Category("General")]
        [DisplayName("Shade ( ) blocks")]
        [Description("Also shade parentheses that span several lines, such as long argument lists.")]
        [DefaultValue(true)]
        public bool IncludeParentheses { get; set; } = true;

        [Category("General")]
        [DisplayName("Shade [ ] blocks")]
        [Description("Also shade square brackets that span several lines, such as collection initialisers.")]
        [DefaultValue(true)]
        public bool IncludeSquareBrackets { get; set; } = true;

        [Category("General")]
        [DisplayName("Right edge")]
        [Description("FitContent ends each box after its longest line. EditorEdge stretches boxes to the right edge of the editor.")]
        [DefaultValue(RightEdgeMode.FitContent)]
        public RightEdgeMode RightEdge { get; set; } = RightEdgeMode.FitContent;

        [Category("General")]
        [DisplayName("Corner radius")]
        [Description("Roundness of box corners, in pixels (0 to 20).")]
        [DefaultValue(3.0)]
        public double CornerRadius { get; set; } = 3;

        [Category("General")]
        [DisplayName("Border thickness")]
        [Description("Width of box borders, in pixels (0 to 5).")]
        [DefaultValue(1.0)]
        public double BorderThickness { get; set; } = 1;

        [Category("Depth 01")]
        [DisplayName("Depth 1 background")]
        [Description("Fill colour for blocks nested 1 deep (outermost block). Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#4C8DFF1F")]
        public string Depth01Background { get; set; } = "#4C8DFF1F";

        [Category("Depth 01")]
        [DisplayName("Depth 1 border")]
        [Description("Border colour for blocks nested 1 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#4C8DFF66")]
        public string Depth01Border { get; set; } = "#4C8DFF66";

        [Category("Depth 02")]
        [DisplayName("Depth 2 background")]
        [Description("Fill colour for blocks nested 2 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#3CCB7F1F")]
        public string Depth02Background { get; set; } = "#3CCB7F1F";

        [Category("Depth 02")]
        [DisplayName("Depth 2 border")]
        [Description("Border colour for blocks nested 2 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#3CCB7F66")]
        public string Depth02Border { get; set; } = "#3CCB7F66";

        [Category("Depth 03")]
        [DisplayName("Depth 3 background")]
        [Description("Fill colour for blocks nested 3 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#F5B83D1F")]
        public string Depth03Background { get; set; } = "#F5B83D1F";

        [Category("Depth 03")]
        [DisplayName("Depth 3 border")]
        [Description("Border colour for blocks nested 3 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#F5B83D66")]
        public string Depth03Border { get; set; } = "#F5B83D66";

        [Category("Depth 04")]
        [DisplayName("Depth 4 background")]
        [Description("Fill colour for blocks nested 4 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#B47CFF1F")]
        public string Depth04Background { get; set; } = "#B47CFF1F";

        [Category("Depth 04")]
        [DisplayName("Depth 4 border")]
        [Description("Border colour for blocks nested 4 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#B47CFF66")]
        public string Depth04Border { get; set; } = "#B47CFF66";

        [Category("Depth 05")]
        [DisplayName("Depth 5 background")]
        [Description("Fill colour for blocks nested 5 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#FF6B9A1F")]
        public string Depth05Background { get; set; } = "#FF6B9A1F";

        [Category("Depth 05")]
        [DisplayName("Depth 5 border")]
        [Description("Border colour for blocks nested 5 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#FF6B9A66")]
        public string Depth05Border { get; set; } = "#FF6B9A66";

        [Category("Depth 06")]
        [DisplayName("Depth 6 background")]
        [Description("Fill colour for blocks nested 6 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#2EC4C41F")]
        public string Depth06Background { get; set; } = "#2EC4C41F";

        [Category("Depth 06")]
        [DisplayName("Depth 6 border")]
        [Description("Border colour for blocks nested 6 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#2EC4C466")]
        public string Depth06Border { get; set; } = "#2EC4C466";

        [Category("Depth 07")]
        [DisplayName("Depth 7 background")]
        [Description("Fill colour for blocks nested 7 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#FF8A3D1F")]
        public string Depth07Background { get; set; } = "#FF8A3D1F";

        [Category("Depth 07")]
        [DisplayName("Depth 7 border")]
        [Description("Border colour for blocks nested 7 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#FF8A3D66")]
        public string Depth07Border { get; set; } = "#FF8A3D66";

        [Category("Depth 08")]
        [DisplayName("Depth 8 background")]
        [Description("Fill colour for blocks nested 8 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#6B7BFF1F")]
        public string Depth08Background { get; set; } = "#6B7BFF1F";

        [Category("Depth 08")]
        [DisplayName("Depth 8 border")]
        [Description("Border colour for blocks nested 8 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#6B7BFF66")]
        public string Depth08Border { get; set; } = "#6B7BFF66";

        [Category("Depth 09")]
        [DisplayName("Depth 9 background")]
        [Description("Fill colour for blocks nested 9 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#9ACD321F")]
        public string Depth09Background { get; set; } = "#9ACD321F";

        [Category("Depth 09")]
        [DisplayName("Depth 9 border")]
        [Description("Border colour for blocks nested 9 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#9ACD3266")]
        public string Depth09Border { get; set; } = "#9ACD3266";

        [Category("Depth 10")]
        [DisplayName("Depth 10 background")]
        [Description("Fill colour for blocks nested 10 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#FF5C5C1F")]
        public string Depth10Background { get; set; } = "#FF5C5C1F";

        [Category("Depth 10")]
        [DisplayName("Depth 10 border")]
        [Description("Border colour for blocks nested 10 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#FF5C5C66")]
        public string Depth10Border { get; set; } = "#FF5C5C66";

        protected override void OnApply(PageApplyEventArgs e)
        {
            base.OnApply(e);
            if (e.ApplyBehavior == ApplyKind.Apply)
            {
                Publish();
            }
        }

        public override void LoadSettingsFromStorage()
        {
            base.LoadSettingsFromStorage();
            Publish();
        }

        public override void ResetSettings()
        {
            base.ResetSettings();
            Publish();
        }

        /// <summary>Pushes the page's values to every open editor.</summary>
        public void Publish()
        {
            BlockShadeSettings.Publish(new BlockShadeSettings
            {
                Enabled = Enabled,
                IncludeParentheses = IncludeParentheses,
                IncludeSquareBrackets = IncludeSquareBrackets,
                RightEdge = RightEdge,
                CornerRadius = Clamp(CornerRadius, 0, 20),
                BorderThickness = Clamp(BorderThickness, 0, 5),
                Depths = new[]
                {
                new DepthColors(Depth01Background, Depth01Border),
                new DepthColors(Depth02Background, Depth02Border),
                new DepthColors(Depth03Background, Depth03Border),
                new DepthColors(Depth04Background, Depth04Border),
                new DepthColors(Depth05Background, Depth05Border),
                new DepthColors(Depth06Background, Depth06Border),
                new DepthColors(Depth07Background, Depth07Border),
                new DepthColors(Depth08Background, Depth08Border),
                new DepthColors(Depth09Background, Depth09Border),
                new DepthColors(Depth10Background, Depth10Border),
                },
            });
        }

        private static double Clamp(double value, double min, double max)
        {
            if (double.IsNaN(value)) return min;
            return value < min ? min : value > max ? max : value;
        }
    }
}
