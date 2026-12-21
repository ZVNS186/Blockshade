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
        [DefaultValue("#1E2632")]
        public string Depth01Background { get; set; } = "#1E2632";

        [Category("Depth 01")]
        [DisplayName("Depth 1 border")]
        [Description("Border colour for blocks nested 1 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#2C3A4E")]
        public string Depth01Border { get; set; } = "#2C3A4E";

        [Category("Depth 02")]
        [DisplayName("Depth 2 background")]
        [Description("Fill colour for blocks nested 2 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#1F2C27")]
        public string Depth02Background { get; set; } = "#1F2C27";

        [Category("Depth 02")]
        [DisplayName("Depth 2 border")]
        [Description("Border colour for blocks nested 2 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#2E4539")]
        public string Depth02Border { get; set; } = "#2E4539";

        [Category("Depth 03")]
        [DisplayName("Depth 3 background")]
        [Description("Fill colour for blocks nested 3 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#2E2A1D")]
        public string Depth03Background { get; set; } = "#2E2A1D";

        [Category("Depth 03")]
        [DisplayName("Depth 3 border")]
        [Description("Border colour for blocks nested 3 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#4A432A")]
        public string Depth03Border { get; set; } = "#4A432A";

        [Category("Depth 04")]
        [DisplayName("Depth 4 background")]
        [Description("Fill colour for blocks nested 4 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#2A2233")]
        public string Depth04Background { get; set; } = "#2A2233";

        [Category("Depth 04")]
        [DisplayName("Depth 4 border")]
        [Description("Border colour for blocks nested 4 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#42344F")]
        public string Depth04Border { get; set; } = "#42344F";

        [Category("Depth 05")]
        [DisplayName("Depth 5 background")]
        [Description("Fill colour for blocks nested 5 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#301F27")]
        public string Depth05Background { get; set; } = "#301F27";

        [Category("Depth 05")]
        [DisplayName("Depth 5 border")]
        [Description("Border colour for blocks nested 5 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#4D2F3C")]
        public string Depth05Border { get; set; } = "#4D2F3C";

        [Category("Depth 06")]
        [DisplayName("Depth 6 background")]
        [Description("Fill colour for blocks nested 6 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#1D2C2E")]
        public string Depth06Background { get; set; } = "#1D2C2E";

        [Category("Depth 06")]
        [DisplayName("Depth 6 border")]
        [Description("Border colour for blocks nested 6 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#2B4548")]
        public string Depth06Border { get; set; } = "#2B4548";

        [Category("Depth 07")]
        [DisplayName("Depth 7 background")]
        [Description("Fill colour for blocks nested 7 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#2E241C")]
        public string Depth07Background { get; set; } = "#2E241C";

        [Category("Depth 07")]
        [DisplayName("Depth 7 border")]
        [Description("Border colour for blocks nested 7 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#4A3829")]
        public string Depth07Border { get; set; } = "#4A3829";

        [Category("Depth 08")]
        [DisplayName("Depth 8 background")]
        [Description("Fill colour for blocks nested 8 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#22283A")]
        public string Depth08Background { get; set; } = "#22283A";

        [Category("Depth 08")]
        [DisplayName("Depth 8 border")]
        [Description("Border colour for blocks nested 8 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#343D5C")]
        public string Depth08Border { get; set; } = "#343D5C";

        [Category("Depth 09")]
        [DisplayName("Depth 9 background")]
        [Description("Fill colour for blocks nested 9 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#262E1C")]
        public string Depth09Background { get; set; } = "#262E1C";

        [Category("Depth 09")]
        [DisplayName("Depth 9 border")]
        [Description("Border colour for blocks nested 9 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#3C4A2A")]
        public string Depth09Border { get; set; } = "#3C4A2A";

        [Category("Depth 10")]
        [DisplayName("Depth 10 background")]
        [Description("Fill colour for blocks nested 10 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA (alpha last, like CSS). Leave empty for no fill.")]
        [DefaultValue("#301F1F")]
        public string Depth10Background { get; set; } = "#301F1F";

        [Category("Depth 10")]
        [DisplayName("Depth 10 border")]
        [Description("Border colour for blocks nested 10 deep. Hex: #RGB, #RRGGBB or #RRGGBBAA. Leave empty for no border.")]
        [DefaultValue("#4D2F2F")]
        public string Depth10Border { get; set; } = "#4D2F2F";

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
