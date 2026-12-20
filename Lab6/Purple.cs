using System;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab6
{
    public class Purple
    {
        private string Reverse(string text, int start, int end)
        {
            if (start < 0 || end >= text.Length || start > end)
                return null;
            char[] chars = text.ToCharArray();
            Array.Reverse(chars, start, end - start + 1);
            return new string(chars);
        }
        private bool IsWordChar(char c)
        {
            return char.IsLetterOrDigit(c) || c == '-' || c == '\'' || c == '`';
        }
        private bool IsWord(string s)
        {
            bool hasLetter = false;
            foreach (char c in s)
            {
                if (char.IsDigit(c))
                    return false;
                if (char.IsLetter(c))
                    hasLetter = true;
            }
            return hasLetter;
        }
        private string[] spltinl(string input, int lineSize)
        {
            if (string.IsNullOrEmpty(input) || lineSize <= 0)
                return Array.Empty<string>();
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] lines = new string[words.Length];
            int count = 0;
            var current = new System.Text.StringBuilder();
            foreach (string word in words)
            {
                if (current.Length == 0)
                    current.Append(word);
                else if (current.Length + word.Length + 1 <= lineSize)
                    current.Append(' ').Append(word);
                else
                {
                    lines[count] = current.ToString().Trim();
                    count++;
                    current.Clear();
                    current.Append(word);
                }
            }
            if (current.Length > 0)
            {
                lines[count] = current.ToString().Trim();
                count++;
            }
            Array.Resize(ref lines, count);
            return lines;
        }
        private string addsp(string input, int LineSize)
        {
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length <= 1 || input.Length >= LineSize)
                return input;
            int g = words.Length - 1;
            int ExtraSp = LineSize - input.Length;
            int allin = ExtraSp / g;
            int perv = ExtraSp % g;
            var sp = new System.Text.StringBuilder();
            for (int i = 0; i < words.Length; i++)
            {
                sp.Append(words[i]);
                if (i < g)
                {
                    int spacecount = 1 + allin + (i < perv ? 1 : 0);
                    sp.Append(' ', spacecount);
                }
            }
            return sp.ToString();
        }
        private char[] GetCodes(string text, int n)
        {
            char[] codes = new char[0];
            for (int c = 32; c <= 126 && codes.Length < n; c++)
            {
                if (text.IndexOf((char)c) < 0)
                {
                    Array.Resize(ref codes, codes.Length + 1);
                    codes[codes.Length - 1] = (char)c;
                }
            }
            return codes;
        }
        private string[] GetWords(string text)
        {
            var a = Regex.Matches(text, @"(?<!\d|\p{L})[\p{L}\-\']+(?!\d|\p{L})");
            var b = new string[a.Count];
            for (int i = 0; i < a.Count; i++)
                b[i] = a[i].Value;
            return b;
        }
        public string Task1(string text)
        {
            string answer = null;

            // code here
            answer = text;
            int i = 0;
            while (i < answer.Length)
            {
                if (IsWordChar(answer[i]))
                {
                    int start = i;
                    while (i < answer.Length && IsWordChar(answer[i]))
                        i++;
                    if (IsWord(answer.Substring(start, i - start)))
                        answer = Reverse(answer, start, i - 1);
                }
                else i++;
            }
            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            string[] input = spltinl(text, lineSize);
            for (int i = 0; i < input.Length - 1; i++)
            {
                input[i] = addsp(input[i], lineSize);
            }
            answer = input;
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (n < 0)
            {
                return null;
            }
            string[] pairs = new string[0];
            int[] counts = new int[0];
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string pair = text.Substring(i, 2);
                    int pos = Array.IndexOf(pairs, pair);
                    if (pos == -1)
                    {
                        Array.Resize(ref pairs, pairs.Length + 1);
                        Array.Resize(ref counts, counts.Length + 1);
                        pairs[pairs.Length - 1] = pair;
                        counts[counts.Length - 1] = 1;
                    }
                    else
                        counts[pos]++;
                }
            }
            char[] codes = GetCodes(text, n);
            int size = Math.Min(n, Math.Min(pairs.Length, codes.Length));
            table = new (string, char)[size];
            answer = text;
            for (int k = 0; k < size; k++)
            {
                int best = 0;
                for (int j = 1; j < pairs.Length; j++)
                {
                    if (counts[j] > counts[best])
                        best = j;
                }
                table[k] = (pairs[best], codes[k]);
                answer = answer.Replace(pairs[best], codes[k].ToString());
                counts[best] = -1;
            }

            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here

            var a = GetWords(text);
            int[,] temp = new int[20, 2];
            foreach (var x in a)
            {
                int b = Regex.Count(x, @"[AEIOUYaeiouyАЕЁИОУЭЮЯЫёуеыаоэяию]");
                if (b == 0) temp[0, 1]++;
                else temp[b - 1, 1]++;
            }
            int i;
            for (i = 20; i > 1; i--)
                if (temp[i - 1, 1] != 0) break;
            answer = new int[i, 2];
            for (int j = 0; j < i; j++)
            {
                answer[j, 0] = j + 1;
                answer[j, 1] = temp[j, 1];
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            texts = new string[symbols.Length];
            string[][] opa = new string[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = string.Concat(symbols[i]);
                opa[i] = GetWords(texts[i].ToLower());
                texts[i] = Regex.Replace(texts[i], @"(?<=[.!?]) ", "\r\n");

                foreach (string s in opa[i])
                {
                    if (Regex.IsMatch(s, @"[\p{L}-']+"))
                    {
                        if (!words[i].Contains(s))
                        {
                            answer++;
                            words[i] = words[i].Append(s).ToArray();
                        }
                    }
                }
            }

            // end

            return answer;
        }
    }
}
