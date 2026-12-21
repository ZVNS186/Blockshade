using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace BlockShade.Rendering
{
    internal readonly struct BoxStyle
    {
        public BoxStyle(Brush fill, Pen border)
        {
            Fill = fill;
            Border = border;
        }

        public Brush Fill { get; }
        public Pen Border { get; }
    }

    internal readonly struct Box
    {
        public Box(Rect rect, BoxStyle style)
        {
            Rect = rect;
            Style = style;
        }

        public Rect Rect { get; }
        public BoxStyle Style { get; }
    }

    /// <summary>
    /// One element that draws every box for the visible part of the editor. Boxes are in the
    /// editor's text coordinates and drawn in order, so parents go first and children on top.
    /// </summary>
    internal sealed class BlocksVisual : FrameworkElement
    {
        private readonly List<Box> _boxes = new List<Box>();
        private double _cornerRadius;

        public BlocksVisual()
        {
            IsHitTestVisible = false;
            Focusable = false;
            SnapsToDevicePixels = true;
        }

        public void SetBoxes(List<Box> boxes, double cornerRadius)
        {
            _boxes.Clear();
            _boxes.AddRange(boxes);
            _cornerRadius = cornerRadius;
            InvalidateVisual();
        }

        public void Clear()
        {
            if (_boxes.Count == 0) return;
            _boxes.Clear();
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            foreach (Box box in _boxes)
            {
                dc.DrawRoundedRectangle(box.Style.Fill, box.Style.Border, box.Rect, _cornerRadius, _cornerRadius);
            }
        }
    }
}
