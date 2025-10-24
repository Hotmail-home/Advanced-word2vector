using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Dictionary.Dictionary;
using TextAnalysisSystem.Math;

namespace WordToVec
{
    public class VectorizedDictionary
    {
        private readonly Dictionary<string, VectorizedWord> _wordMap;
        private readonly IComparer<Word> _comparator;

        public VectorizedDictionary(IComparer<Word> comparator)
        {
            _wordMap = new Dictionary<string, VectorizedWord>();
            _comparator = comparator;
        }

        public VectorizedDictionary(string fileName, IComparer<Word> comparator)
        {
            _wordMap = new Dictionary<string, VectorizedWord>();
            _comparator = comparator;
            LoadFromFile(fileName);
        }

        private void LoadFromFile(string fileName)
        {
            using (var reader = new StreamReader(fileName))
            {
                var firstLine = reader.ReadLine();
                if (firstLine != null)
                {
                    var parts = firstLine.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    var wordCount = int.Parse(parts[0]);
                    var vectorSize = int.Parse(parts[1]);

                    for (int i = 0; i < wordCount; i++)
                    {
                        var line = reader.ReadLine();
                        if (line != null)
                        {
                            var tokens = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                            var word = tokens[0];
                            var vector = new Vector(0, 0);
                            
                            for (int j = 1; j < tokens.Length; j++)
                            {
                                vector.Add(double.Parse(tokens[j]));
                            }
                            
                            _wordMap[word] = new VectorizedWord(word, vector);
                        }
                    }
                }
            }
        }

        public int Size()
        {
            return _wordMap.Count;
        }

        public void AddWord(VectorizedWord word)
        {
            _wordMap[word.GetName()] = word;
        }

        public Word GetWord(string wordName)
        {
            if (_wordMap.ContainsKey(wordName))
            {
                return _wordMap[wordName];
            }
            return null;
        }

        public Word GetWord(int index)
        {
            var values = new List<VectorizedWord>(_wordMap.Values);
            values.Sort(_comparator);
            return values[index];
        }

        public List<VectorizedWord> GetSimilarWords(string wordName, int count)
        {
            if (!_wordMap.ContainsKey(wordName))
                return new List<VectorizedWord>();

            var targetWord = _wordMap[wordName];
            var similarities = new List<(VectorizedWord word, double similarity)>();

            foreach (var word in _wordMap.Values)
            {
                if (word.GetName() != wordName)
                {
                    var similarity = targetWord.GetVector().CosineSimilarity(word.GetVector());
                    similarities.Add((word, similarity));
                }
            }

            similarities.Sort((a, b) => b.similarity.CompareTo(a.similarity));
            
            var result = new List<VectorizedWord>();
            for (int i = 0; i < System.Math.Min(count, similarities.Count); i++)
            {
                result.Add(similarities[i].word);
            }

            return result;
        }
    }
}