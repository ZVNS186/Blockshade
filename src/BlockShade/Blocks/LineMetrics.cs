using System;

namespace BlockShade.Blocks
{
    /// <summary>Per-line indentation and length, in columns with tabs expanded.</summary>
    internal sealed class LineMetrics
    {
        private readonly int[] _indent;   // -1 for a blank line
        private readonly int[] _endColumn;

        private LineMetrics(int[] indent, int[] endColumn)
        {
            _indent = indent;
            _endColumn = endColumn;
        }

        public int LineCount => _indent.Length;

        public static LineMetrics Compute(string text, int lineCount, int tabSize)
        {
            if (tabSize < 1) tabSize = 4;
            var indent = new int[Math.Max(lineCount, 1)];
            var end = new int[indent.Length];

            int line = 0, column = 0, firstNonBlank = -1, lastEnd = 0;
            int n = text.Length;

            for (int i = 0; i < n; i++)
            {
                char c = text[i];
                bool isBreak = c == '\r' || c == '\n' || c == '\u0085' || c == '\u2028' || c == '\u2029';
                if (isBreak)
                {
                    if (c == '\r' && i + 1 < n && text[i + 1] == '\n') i++;
                    Store(indent, end, line, firstNonBlank, lastEnd);
                    line++;
                    column = 0;
                    firstNonBlank = -1;
                    lastEnd = 0;
                }
                else if (c == '\t')
                {
                    column = (column / tabSize + 1) * tabSize;
                }
                else if (c == ' ')
                {
                    column++;
                }
                else
                {
                    if (firstNonBlank < 0) firstNonBlank = column;
                    column++;
                    lastEnd = column;
                }
            }

            Store(indent, end, line, firstNonBlank, lastEnd);
            return new LineMetrics(indent, end);
        }

        private static void Store(int[] indent, int[] end, int line, int firstNonBlank, int lastEnd)
        {
            if (line >= indent.Length) return;
            indent[line] = firstNonBlank;
            end[line] = lastEnd;
        }

        /// <summary>Smallest indentation and largest line end across the lines, inclusive.</summary>
        public void Measure(int startLine, int endLine, out int left, out int right)
        {
            left = int.MaxValue;
            right = 0;
            int last = Math.Min(endLine, _indent.Length - 1);
            for (int i = Math.Max(startLine, 0); i <= last; i++)
            {
                int ind = _indent[i];
                if (ind < 0) continue;
                if (ind < left) left = ind;
                if (_endColumn[i] > right) right = _endColumn[i];
            }

            if (left == int.MaxValue) left = 0;
        }
    }
}
