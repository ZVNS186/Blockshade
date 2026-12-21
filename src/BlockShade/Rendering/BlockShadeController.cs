using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using BlockShade.Blocks;
using BlockShade.Options;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace BlockShade.Rendering
{
    /// <summary>
    /// One per editor. Re-scans the text when it changes and redraws the boxes whenever the
    /// editor lays out its lines (scrolling, typing, zooming, resizing).
    /// </summary>
    internal sealed class BlockShadeController
    {
        public const string LayerName = "BlockShade";

        private const double LeftPadding = 3;     // gap between a box's left edge and its text
        private const double NestedInset = 2;     // minimum gap between a box and its parent's edge
        private const double OffscreenMargin = 20; // boxes that run off screen end out of sight

        private readonly IWpfTextView _view;
        private readonly BlocksVisual _visual;
        private readonly List<Box> _boxes = new List<Box>();

        private BlockModel _model;
        private ITextSnapshot _modelSnapshot;
        private BoxStyle[] _styles;
        private double[] _left = Array.Empty<double>();
        private double[] _right = Array.Empty<double>();

        public BlockShadeController(IWpfTextView view)
        {
            _view = view;
            _visual = new BlocksVisual();

            IAdornmentLayer layer = view.GetAdornmentLayer(LayerName);
            layer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, this, _visual, null);

            _view.LayoutChanged += OnLayoutChanged;
            _view.ViewportWidthChanged += OnViewportChanged;
            _view.ViewportLeftChanged += OnViewportChanged;
            _view.Options.OptionChanged += OnEditorOptionChanged;
            _view.Closed += OnClosed;
            BlockShadeSettings.Changed += OnSettingsChanged;
        }

        private void OnClosed(object sender, EventArgs e)
        {
            _view.LayoutChanged -= OnLayoutChanged;
            _view.ViewportWidthChanged -= OnViewportChanged;
            _view.ViewportLeftChanged -= OnViewportChanged;
            _view.Options.OptionChanged -= OnEditorOptionChanged;
            _view.Closed -= OnClosed;
            BlockShadeSettings.Changed -= OnSettingsChanged;
        }

        private void OnLayoutChanged(object sender, TextViewLayoutChangedEventArgs e) => Update();

        private void OnViewportChanged(object sender, EventArgs e)
        {
            if (BlockShadeSettings.Current.RightEdge == RightEdgeMode.EditorEdge) UpdateIfIdle();
        }

        private void OnEditorOptionChanged(object sender, EditorOptionChangedEventArgs e)
        {
            if (e.OptionId == DefaultOptions.TabSizeOptionId.Name)
            {
                _model = null;
                UpdateIfIdle();
            }
        }

        private void OnSettingsChanged(object sender, EventArgs e)
        {
            _model = null;
            _styles = null;
            UpdateIfIdle();
        }

        private void UpdateIfIdle()
        {
            // During layout the view will raise LayoutChanged itself, and its lines can't be read yet.
            if (!_view.IsClosed && !_view.InLayout) Update();
        }

        private void Update()
        {
            BlockShadeSettings settings = BlockShadeSettings.Current;
            if (!settings.Enabled || _view.IsClosed)
            {
                _visual.Clear();
                return;
            }

            ITextSnapshot snapshot = _view.TextSnapshot;
            if (_model == null || _modelSnapshot != snapshot)
            {
                _model = BuildModel(snapshot, settings);
                _modelSnapshot = snapshot;
            }

            if (_styles == null) _styles = CreateStyles(settings);

            LayoutBoxes(snapshot, settings);
            _visual.SetBoxes(_boxes, settings.CornerRadius);
        }

        private BlockModel BuildModel(ITextSnapshot snapshot, BlockShadeSettings settings)
        {
            string text = snapshot.GetText();
            int tabSize = _view.Options.GetOptionValue(DefaultOptions.TabSizeOptionId);
            LineMetrics metrics = LineMetrics.Compute(text, snapshot.LineCount, tabSize);
            List<RawBlock> raw = CSharpBlockScanner.Scan(text, settings.IncludeParentheses, settings.IncludeSquareBrackets);
            return BlockModel.Build(raw, metrics);
        }

        private void LayoutBoxes(ITextSnapshot snapshot, BlockShadeSettings settings)
        {
            _boxes.Clear();

            ITextViewLineCollection lines = _view.TextViewLines;
            if (lines == null || lines.Count == 0 || _styles.Length == 0) return;

            BlockInfo[] blocks = _model.Blocks;
            if (_left.Length < blocks.Length)
            {
                _left = new double[blocks.Length];
                _right = new double[blocks.Length];
            }

            int firstLine = snapshot.GetLineNumberFromPosition(lines[0].Start.Position);
            int lastLine = snapshot.GetLineNumberFromPosition(lines[lines.Count - 1].End.Position);

            double columnWidth = _view.FormattedLineSource.ColumnWidth;
            double textLeft = _view.FormattedLineSource.BaseIndentation;
            bool toEditorEdge = settings.RightEdge == RightEdgeMode.EditorEdge;
            double editorRight = _view.ViewportRight - 2;

            // Pass 1: horizontal extents. Blocks are sorted parents-first, so a parent's numbers
            // are ready before its children need them.
            var visible = new List<int>();
            for (int i = 0; i < blocks.Length; i++)
            {
                BlockInfo b = blocks[i];
                if (b.StartLine > lastLine) break;
                if (b.EndLine < firstLine) continue;

                double left = textLeft + b.LeftColumn * columnWidth - LeftPadding;
                double right = textLeft + b.RightColumn * columnWidth + columnWidth;

                if (b.Parent >= 0)
                {
                    left = Math.Max(left, _left[b.Parent] + NestedInset);
                    if (toEditorEdge) right = _right[b.Parent] - NestedInset;
                }
                else if (toEditorEdge)
                {
                    right = editorRight;
                }

                _left[i] = left;
                _right[i] = right;
                visible.Add(i);
            }

            // Pass 2 (fit-content only): grow each parent so it wraps its children.
            if (!toEditorEdge)
            {
                for (int k = visible.Count - 1; k >= 0; k--)
                {
                    int i = visible[k];
                    int parent = blocks[i].Parent;
                    if (parent >= 0)
                    {
                        _right[parent] = Math.Max(_right[parent], _right[i] + NestedInset);
                    }
                }
            }

            double border = settings.BorderThickness;
            double half = border / 2;
            foreach (int i in visible)
            {
                BlockInfo b = blocks[i];
                double top = b.StartLine < firstLine
                    ? _view.ViewportTop - OffscreenMargin
                    : FindLine(lines, snapshot.GetLineFromLineNumber(b.StartLine).Start).Top;
                double bottom = b.EndLine > lastLine
                    ? _view.ViewportBottom + OffscreenMargin
                    : FindLine(lines, snapshot.GetLineFromLineNumber(b.EndLine).End).Bottom;

                double left = Math.Round(_left[i]) + half;
                double right = Math.Round(_right[i]) - half;
                if (right - left < 4 || bottom - top < 1) continue;

                var rect = new Rect(left, Math.Round(top) + half, right - left, Math.Max(0, Math.Round(bottom) - Math.Round(top) - border));
                _boxes.Add(new Box(rect, _styles[b.Depth % _styles.Length]));
            }
        }

        /// <summary>
        /// The last formatted line starting at or before the position. Unlike a direct lookup this
        /// also works for text hidden inside a collapsed region.
        /// </summary>
        private static ITextViewLine FindLine(ITextViewLineCollection lines, SnapshotPoint point)
        {
            int lo = 0, hi = lines.Count - 1, found = 0;
            while (lo <= hi)
            {
                int mid = (lo + hi) / 2;
                if (lines[mid].Start.Position <= point.Position)
                {
                    found = mid;
                    lo = mid + 1;
                }
                else
                {
                    hi = mid - 1;
                }
            }
            return lines[found];
        }

        private static BoxStyle[] CreateStyles(BlockShadeSettings settings)
        {
            var styles = new BoxStyle[settings.Depths.Count];
            for (int i = 0; i < styles.Length; i++)
            {
                DepthColors colors = settings.Depths[i];

                Brush fill = null;
                if (HexColor.TryParse(colors.Background, out Color fillColor))
                {
                    fill = new SolidColorBrush(fillColor);
                    fill.Freeze();
                }

                Pen pen = null;
                if (settings.BorderThickness > 0 && HexColor.TryParse(colors.Border, out Color borderColor))
                {
                    var borderBrush = new SolidColorBrush(borderColor);
                    borderBrush.Freeze();
                    pen = new Pen(borderBrush, settings.BorderThickness);
                    pen.Freeze();
                }

                styles[i] = new BoxStyle(fill, pen);
            }
            return styles;
        }
    }
}
