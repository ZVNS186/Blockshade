using System.Collections.Generic;

namespace BlockShade.Blocks
{
    /// <summary>
    /// Finds the multi-line { } ( ) [ ] blocks in C# source. It is a small lexer, not a parser:
    /// it only needs to know which brackets are code, so it skips comments, strings (regular,
    /// verbatim, interpolated and raw) and char literals. It is fast enough to run on every edit.
    /// </summary>
    internal static class CSharpBlockScanner
    {
        private struct Open
        {
            public char Close;
            public int Line;
        }

        public static List<RawBlock> Scan(string text, bool parentheses, bool squareBrackets)
        {
            var blocks = new List<RawBlock>();
            var stack = new List<Open>();
            int n = text.Length;
            int line = 0;

            for (int i = 0; i < n; i++)
            {
                char c = text[i];
                switch (c)
                {
                    case '\r':
                        if (i + 1 < n && text[i + 1] == '\n') i++;
                        line++;
                        break;
                    case '\n':
                    case '\u0085':
                    case '\u2028':
                    case '\u2029':
                        line++;
                        break;

                    case '/':
                        if (i + 1 < n && text[i + 1] == '/')
                        {
                            i = SkipToLineEnd(text, i);
                        }
                        else if (i + 1 < n && text[i + 1] == '*')
                        {
                            i = SkipBlockComment(text, i + 2, ref line);
                        }
                        break;

                    case '\'':
                        i = SkipSingleLineQuoted(text, i + 1, '\'');
                        break;

                    case '"':
                    case '@':
                    case '$':
                        i = SkipStringLiteral(text, i, ref line);
                        break;

                    case '{':
                        stack.Add(new Open { Close = '}', Line = line });
                        break;
                    case '(':
                        if (parentheses) stack.Add(new Open { Close = ')', Line = line });
                        break;
                    case '[':
                        if (squareBrackets) stack.Add(new Open { Close = ']', Line = line });
                        break;

                    case '}':
                        Close(stack, blocks, '}', line);
                        break;
                    case ')':
                        if (parentheses) Close(stack, blocks, ')', line);
                        break;
                    case ']':
                        if (squareBrackets) Close(stack, blocks, ']', line);
                        break;
                }
            }

            return blocks;
        }

        private static void Close(List<Open> stack, List<RawBlock> blocks, char close, int line)
        {
            // Match the nearest opener of the same kind. Anything opened above it was never
            // closed (unfinished code while typing), so it is dropped.
            for (int k = stack.Count - 1; k >= 0; k--)
            {
                if (stack[k].Close != close) continue;

                int startLine = stack[k].Line;
                stack.RemoveRange(k, stack.Count - k);
                if (line > startLine)
                {
                    blocks.Add(new RawBlock(startLine, line));
                }
                return;
            }
        }

        private static bool IsLineBreak(char c) =>
            c == '\r' || c == '\n' || c == '\u0085' || c == '\u2028' || c == '\u2029';

        /// <summary>Returns the index of the last character before the line break.</summary>
        private static int SkipToLineEnd(string text, int i)
        {
            while (i + 1 < text.Length && !IsLineBreak(text[i + 1])) i++;
            return i;
        }

        /// <summary>Counts a line break at <paramref name="i"/>, treating \r\n as one. Returns the index to continue from.</summary>
        private static int CountBreak(string text, int i, ref int line)
        {
            if (text[i] == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
            line++;
            return i;
        }

        /// <summary><paramref name="i"/> is just after "/*". Returns the index of the closing '/'.</summary>
        private static int SkipBlockComment(string text, int i, ref int line)
        {
            for (; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '*' && i + 1 < text.Length && text[i + 1] == '/') return i + 1;
                if (IsLineBreak(c)) i = CountBreak(text, i, ref line);
            }
            return text.Length - 1;
        }

        /// <summary>
        /// Skips a quoted run that cannot span lines ('x', "abc"). <paramref name="i"/> is just after
        /// the opening quote. Returns the index of the closing quote, or of the last character
        /// before the line break when the literal is unterminated.
        /// </summary>
        private static int SkipSingleLineQuoted(string text, int i, char quote)
        {
            for (; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '\\') { if (i + 1 < text.Length && !IsLineBreak(text[i + 1])) i++; continue; }
                if (c == quote) return i;
                if (IsLineBreak(c)) return i - 1;
            }
            return text.Length - 1;
        }

        /// <summary>
        /// At '"', '@' or '$': skips any C# string literal that starts here and returns the index of
        /// its last character. If no string starts here (for example @identifier), returns <paramref name="start"/>.
        /// </summary>
        private static int SkipStringLiteral(string text, int start, ref int line)
        {
            int n = text.Length;
            int j = start;
            bool verbatim = false;
            bool interpolated = false;
            while (j < n && (text[j] == '$' || text[j] == '@'))
            {
                if (text[j] == '@') verbatim = true; else interpolated = true;
                j++;
            }

            if (j >= n || text[j] != '"') return start;

            int quotes = 0;
            while (j + quotes < n && text[j + quotes] == '"') quotes++;

            if (quotes >= 3)
            {
                return SkipRawString(text, j + quotes, quotes, ref line);
            }

            if (quotes == 2)
            {
                return j + 1; // empty string ""
            }

            int i = j + 1;
            if (verbatim)
            {
                // @"..." spans lines; "" is an escaped quote.
                for (; i < n; i++)
                {
                    char c = text[i];
                    if (c == '"')
                    {
                        if (i + 1 < n && text[i + 1] == '"') { i++; continue; }
                        return i;
                    }
                    if (IsLineBreak(c)) i = CountBreak(text, i, ref line);
                }
                return n - 1;
            }

            if (!interpolated)
            {
                return SkipSingleLineQuoted(text, i, '"');
            }

            // $"... {expr} ..." on one line. Holes can hold nested braces and strings.
            for (; i < n; i++)
            {
                char c = text[i];
                if (c == '\\') { if (i + 1 < text.Length && !IsLineBreak(text[i + 1])) i++; continue; }
                if (c == '"') return i;
                if (IsLineBreak(c)) return i - 1;
                if (c == '{')
                {
                    if (i + 1 < n && text[i + 1] == '{') { i++; continue; }
                    i = SkipInterpolationHole(text, i + 1);
                    if (i < n && IsLineBreak(text[i])) return i - 1;
                }
            }
            return n - 1;
        }

        /// <summary>Returns the index of the hole's closing '}', or of a line break if it runs off the line.</summary>
        private static int SkipInterpolationHole(string text, int i)
        {
            int depth = 1;
            for (; i < text.Length; i++)
            {
                char c = text[i];
                if (IsLineBreak(c)) return i;
                if (c == '"') i = SkipSingleLineQuoted(text, i + 1, '"');
                else if (c == '\'') i = SkipSingleLineQuoted(text, i + 1, '\'');
                else if (c == '{') depth++;
                else if (c == '}' && --depth == 0) return i;
            }
            return text.Length - 1;
        }

        /// <summary>Raw strings: """ ... """ (any run of 3 or more quotes, closed by the same number).</summary>
        private static int SkipRawString(string text, int i, int quoteCount, ref int line)
        {
            int n = text.Length;
            for (; i < n; i++)
            {
                char c = text[i];
                if (c == '"')
                {
                    int run = 0;
                    while (i + run < n && text[i + run] == '"') run++;
                    if (run >= quoteCount) return i + run - 1;
                    i += run - 1;
                    continue;
                }
                if (IsLineBreak(c)) i = CountBreak(text, i, ref line);
            }
            return n - 1;
        }
    }
}
