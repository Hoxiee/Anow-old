using System.Collections.Generic;
using System.Linq;

namespace Plugins.CommandTerminal
{
    public class CommandAutocomplete
    {
        private readonly List<string> _knownWords = new List<string>();
        private readonly List<string> _buffer = new List<string>();

        public void Register(string word)
        {
            _knownWords.Add(word.ToLower());
        }

        public string[] Complete(ref string text, ref int formatWidth)
        {
            var partialWord = EatLastWord(ref text).ToLower();

            foreach (var known in _knownWords.Where(known => known.StartsWith(partialWord)))
            {
                _buffer.Add(known);

                if (known.Length > formatWidth)
                {
                    formatWidth = known.Length;
                }
            }

            var completions = _buffer.ToArray();
            _buffer.Clear();

            text += PartialWord(completions);
            return completions;
        }

        private string EatLastWord(ref string text)
        {
            var lastSpace = text.LastIndexOf(' ');
            var result = text.Substring(lastSpace + 1);

            text = text.Substring(0, lastSpace + 1);
            return result;
        }

        private string PartialWord(string[] words)
        {
            if (words.Length == 0)
            {
                return "";
            }

            var firstMatch = words[0];
            var partialLength = firstMatch.Length;

            if (words.Length == 1)
            {
                return firstMatch;
            }

            foreach (var word in words)
            {
                if (partialLength > word.Length)
                {
                    partialLength = word.Length;
                }

                for (var i = 0; i < partialLength; i++)
                {
                    if (word[i] != firstMatch[i])
                    {
                        partialLength = i;
                    }
                }
            }

            return firstMatch.Substring(0, partialLength);
        }
    }
}
