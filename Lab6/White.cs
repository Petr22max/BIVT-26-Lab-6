using System;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class White
    {
        #region  place for your methods (2+)

        private const string pattern = @"[\p{L}\d'`-]+";

        public bool IsWord(string word)
        {
            return Regex.IsMatch(word, @"\p{L}") && !Regex.IsMatch(word, @"\d");
        }

        public string[] GetWords(string text)
        {
            MatchCollection matches = Regex.Matches(text, pattern);
            string[] words = new string[matches.Count];
            int count = 0;

            foreach (Match match in matches)
            {
                if (IsWord(match.Value))
                {
                    words[count] = match.Value;
                    count++;
                }
            }

            Array.Resize(ref words, count);
            return words;
        }

        #endregion
        
        public double Task1(string text)
        {
            double answer = 0;
            
            // code here
            int words = GetWords(text).Length;
            string other = Regex.Replace(text, pattern, "");
            int punctuation = Regex.Matches(other, @"\p{P}").Count;
            string sentenceText = Regex.Replace(text, @"(?<=\d)\.(?=\d)", "");
            int sentences = Regex.Matches(sentenceText, @"[.!?]").Count;

            if (sentences > 0)
                answer = (double)(words + punctuation) / sentences;
            // end

            return answer;
        }
        public int Task2(string text, int vowels)
        {
            int answer = 0;
            
            // code here
            string[] words = GetWords(text);
            foreach (string word in words)
            {
                int count = Regex.Matches(word, @"[аеёиоуыэюяaeiouy]", RegexOptions.IgnoreCase).Count;
                if (count == 0)
                    count = 1;

                if (count == vowels)
                    answer++;
            }
            // end

            return answer;
        }
        public string Task3(string text, string[,] table)
        {
            string answer = null;
            
            // code here
            answer = Regex.Replace(text, pattern, match =>
            {
                for (int i = 0; i < table.GetLength(0); i++)
                {
                    if (IsWord(match.Value) && match.Value == table[i, 0])
                        return table[i, 1];
                }

                return match.Value;
            });
            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;
            
            // code here

            
            // end

            return answer;
        }
        public int Task5(char[][] symbols, out char[][] letters)
        {
            int answer = 0;
            letters = null;

            // code here


            // end
            
            return answer;
        }
    }
}