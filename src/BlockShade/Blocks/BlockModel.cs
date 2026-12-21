using System.Collections.Generic;

namespace BlockShade.Blocks
{
    /// <summary>A block as found by a scanner: the lines of its opening and closing bracket.</summary>
    internal readonly struct RawBlock
    {
        public RawBlock(int startLine, int endLine)
        {
            StartLine = startLine;
            EndLine = endLine;
        }

        public int StartLine { get; }
        public int EndLine { get; }
    }

    /// <summary>A block ready to draw, measured in text columns.</summary>
    internal struct BlockInfo
    {
        public int StartLine;
        public int EndLine;

        /// <summary>0 for an outermost block.</summary>
        public int Depth;

        /// <summary>Index of the enclosing block in <see cref="BlockModel.Blocks"/>, or -1.</summary>
        public int Parent;

        /// <summary>Smallest indentation of any non-blank line in the block (tabs expanded).</summary>
        public int LeftColumn;

        /// <summary>Column just after the longest line in the block (trailing spaces ignored).</summary>
        public int RightColumn;
    }

    /// <summary>All blocks of one snapshot, sorted so every parent comes before its children.</summary>
    internal sealed class BlockModel
    {
        private BlockModel(BlockInfo[] blocks) => Blocks = blocks;

        public BlockInfo[] Blocks { get; }

        public static BlockModel Build(List<RawBlock> raw, LineMetrics metrics)
        {
            // Outer blocks first: by start line, then the longest first.
            raw.Sort((a, b) => a.StartLine != b.StartLine
                ? a.StartLine.CompareTo(b.StartLine)
                : b.EndLine.CompareTo(a.EndLine));

            var result = new List<BlockInfo>(raw.Count);
            var stack = new List<int>();

            foreach (RawBlock r in raw)
            {
                if (r.EndLine <= r.StartLine) continue;

                while (stack.Count > 0)
                {
                    BlockInfo top = result[stack[stack.Count - 1]];
                    if (top.StartLine <= r.StartLine && top.EndLine >= r.EndLine) break;
                    stack.RemoveAt(stack.Count - 1);
                }

                int parent = stack.Count > 0 ? stack[stack.Count - 1] : -1;

                // "Foo(new Bar {" ... "});" makes two blocks on the same lines; draw only one box.
                if (parent >= 0 && result[parent].StartLine == r.StartLine && result[parent].EndLine == r.EndLine)
                {
                    continue;
                }

                metrics.Measure(r.StartLine, r.EndLine, out int left, out int right);

                result.Add(new BlockInfo
                {
                    StartLine = r.StartLine,
                    EndLine = r.EndLine,
                    Depth = stack.Count,
                    Parent = parent,
                    LeftColumn = left,
                    RightColumn = right,
                });
                stack.Add(result.Count - 1);
            }

            return new BlockModel(result.ToArray());
        }
    }
}
