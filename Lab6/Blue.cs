using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Blue
    {
        #region Вспомогательные методы

        private const string WordToken = @"[\p{L}\p{Nd}]+(?:[-'’\x60][\p{L}\p{Nd}]+)*";
        private const string NumberSeparators = ".!?,:\";–()[]{}/";

        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            char[] chars = text.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (IsLetterOrDigit(text[i]))
                    continue;

                if (IsWordJoiner(text[i]) && i > 0 && i < chars.Length - 1 &&
                    IsLetterOrDigit(text[i - 1]) && IsLetterOrDigit(text[i + 1]))
                    continue;

                chars[i] = ' ';
            }

            string[] parts = new string(chars).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] words = new string[parts.Length];
            int count = 0;
            foreach (string part in parts)
            {
                if (!Regex.IsMatch(part, @"\d"))
                {
                    words[count] = part;
                    count++;
                }
            }

            Array.Resize(ref words, count);
            return words;
        }

        public string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            string[] numbers = new string[text.Length / 2 + 1];
            int count = 0;
            for (int start = 0; start < text.Length; start++)
            {
                if (start > 0 && !IsNumberSeparator(text[start - 1]))
                    continue;

                int end = start;
                if (text[end] == '-')
                    end++;

                if (end == text.Length || !IsAsciiDigit(text[end]))
                    continue;

                while (end < text.Length && IsAsciiDigit(text[end]))
                    end++;

                if (end + 1 < text.Length && (text[end] == '.' || text[end] == ',') &&
                    IsAsciiDigit(text[end + 1]))
                {
                    end++;
                    while (end < text.Length && IsAsciiDigit(text[end]))
                        end++;
                }

                if (end == text.Length || IsNumberSeparator(text[end]))
                {
                    numbers[count] = text.Substring(start, end - start);
                    count++;
                }

                start = end - 1;
            }

            Array.Resize(ref numbers, count);
            return numbers;
        }

        public int Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            int i = 0;
            bool negative = text[0] == '-';
            long limit = int.MaxValue;
            if (negative)
            {
                i++;
                limit++;
            }

            if (i == text.Length || !IsAsciiDigit(text[i]))
                return 0;

            long value = 0;
            while (i < text.Length && IsAsciiDigit(text[i]))
            {
                value = value * 10 + (text[i] - '0');
                if (value > limit)
                    return 0;
                i++;
            }

            if (i < text.Length)
            {
                if ((text[i] != '.' && text[i] != ',') || i + 1 == text.Length)
                    return 0;

                for (int digitIndex = i + 1; digitIndex < text.Length; digitIndex++)
                {
                    if (!IsAsciiDigit(text[digitIndex]))
                        return 0;
                }
            }

            if (negative)
                value = -value;

            return (int)value;
        }

        private static bool IsLetterOrDigit(char symbol)
        {
            return Regex.IsMatch("" + symbol, @"[\p{L}\d]");
        }

        private static bool IsAsciiDigit(char symbol)
        {
            return symbol >= '0' && symbol <= '9';
        }

        private static bool IsNumberSeparator(char symbol)
        {
            return NumberSeparators.Contains(symbol) || Regex.IsMatch("" + symbol, @"\s");
        }

        private static bool IsRemovablePunctuation(char symbol)
        {
            return ",:\";–()[]{}/".Contains(symbol);
        }

        private static bool IsWordCharacter(char symbol)
        {
            return IsLetterOrDigit(symbol) || IsWordJoiner(symbol);
        }

        private static bool IsWordJoiner(char symbol)
        {
            return symbol == '-' || symbol == '\'' || symbol == '’' || symbol == '`';
        }

        #endregion

        public string[] Task1(string text, int lineSize)
        {
            if (text == null || lineSize <= 0)
                return null;

            string input = text.Trim();
            MatchCollection tokens = Regex.Matches(input,
                @"\r\n|[\r\n\u2028\u2029]|[^\p{Zs}\r\n\u2028\u2029]+");
            string[] lines = new string[tokens.Count];
            int count = 0;
            int start = -1;
            int end = 0;

            foreach (Match token in tokens)
            {
                if ("\r\n\u2028\u2029".IndexOf(token.Value[0]) >= 0)
                {
                    lines[count++] = start < 0
                        ? ""
                        : input.Substring(start, end - start).TrimEnd();
                    start = -1;
                    continue;
                }

                if (token.Length > lineSize)
                    return null;

                int tokenEnd = token.Index + token.Length;
                if (start >= 0 && tokenEnd - start > lineSize)
                {
                    lines[count++] = input.Substring(start, end - start).TrimEnd();
                    start = -1;
                }

                if (start < 0)
                    start = token.Index;
                end = tokenEnd;
            }

            if (start >= 0)
                lines[count++] = input.Substring(start, end - start).TrimEnd();

            Array.Resize(ref lines, count);
            return lines;
        }

        public string Task2(string text, string sequence)
        {
            if (text == null || string.IsNullOrEmpty(sequence))
                return null;

            bool[] removed = new bool[text.Length];
            foreach (Match token in Regex.Matches(text, WordToken))
            {
                if (Regex.IsMatch(token.Value, @"\p{Nd}") ||
                    !token.Value.Contains(sequence, StringComparison.Ordinal))
                    continue;

                int start = token.Index;
                int end = token.Index + token.Length;
                while (start > 0 && IsRemovablePunctuation(text[start - 1]))
                    start--;
                while (end < text.Length && IsRemovablePunctuation(text[end]))
                    end++;

                Array.Fill(removed, true, start, end - start);
            }

            StringBuilder result = new StringBuilder();
            bool gap = false;
            for (int i = 0; i < text.Length; i++)
            {
                if (removed[i])
                {
                    gap = true;
                    continue;
                }

                char symbol = text[i];
                if (gap && result.Length > 0 && IsWordCharacter(result[result.Length - 1]) &&
                    IsWordCharacter(symbol))
                    result.Append(' ');

                result.Append(symbol);
                gap = false;
            }

            string normalized = Regex.Replace(result.ToString(), @"[\t\p{Zs}]+", " ");
            return Regex.Replace(normalized, @"(?m)^ +| +(?=\r?$)", "").Trim();
        }

        public (char, double)[] Task3(string text)
        {
            if (text == null)
                return null;

            string[] words = GetWords(text);
            return words
                .GroupBy(word => word.ToLowerInvariant()[0])
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key == 'ё' ? 'е' : group.Key)
                .ThenBy(group => group.Key)
                .Select(group => (group.Key, (double)group.Count() / words.Length))
                .ToArray();
        }

        public int Task4(string text)
        {
            long sum = 0;
            foreach (string number in GetNumbers(text))
                sum += Parse(number);

            if (sum < int.MinValue || sum > int.MaxValue)
                return 0;

            return (int)sum;
        }

        public double Task5(char[][] symbols, out string[][] words)
        {
            words = null;
            if (symbols == null)
                return 0;

            words = new string[symbols.Length][];
            if (symbols.Length == 0)
                return 0;

            int[] scores = new int[symbols.Length];
            for (int player = 0; player < symbols.Length; player++)
            {
                string tiles = symbols[player] == null ? "" : new string(symbols[player]);
                words[player] = Regex.Matches(tiles, @"\p{L}+")
                    .Select(word => word.Value)
                    .ToArray();
                scores[player] = words[player].Length;
            }

            Array.Sort(scores);
            int middle = scores.Length / 2;
            double median = scores.Length % 2 == 0
                ? ((double)scores[middle - 1] + scores[middle]) / 2
                : scores[middle];
            return scores[scores.Length - 1] - median;
        }
    }
}
