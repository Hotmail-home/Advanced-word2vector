using System;
using System.Collections.Generic;
using TextAnalysisSystem.Corpus;
using DataStructure;
using Dictionary.Dictionary;

namespace WordToVec
{
    public class Vocabulary
    {
        private readonly List<VocabularyWord> _vocabulary;
        private Dictionary<string, int> _wordMap;
        private int[] _table;
        private int _totalNumberOfWords;

        public Vocabulary(AbstractCorpus corpus)
        {
            _wordMap = new Dictionary<string, int>();
            var counts = new CounterHashMap<string>();
            corpus.Open();
            var sentence = corpus.GetSentence();
            while (sentence != null){
                for (var i = 0; i < sentence.WordCount(); i++){
                    counts.Put(sentence.GetWord(i).GetName());
                }
                _totalNumberOfWords += sentence.WordCount();
                sentence = corpus.GetSentence();
            }
            corpus.Close();
            _vocabulary = new List<VocabularyWord>();
            foreach (var word in counts.Keys){
                _vocabulary.Add(new VocabularyWord(word, counts[word]));
            }
            _vocabulary.Sort();
            CreateUniGramTable();
            ConstructHuffmanTree();
            
            // Sort using custom comparator
            _vocabulary.Sort((x, y) => new TurkishWordComparator().Compare(x, y));
            
            for (var i = 0; i < _vocabulary.Count; i++){
                _wordMap[_vocabulary[i].GetName()] = i;
            }
        }

        public int Size()
        {
            return _vocabulary.Count;
        }

        public int GetPosition(Word word)
        {
            return _wordMap[word.GetName()];
        }

        public int GetTotalNumberOfWords()
        {
            return _totalNumberOfWords;
        }
        
        public VocabularyWord GetWord(int index)
        {
            return _vocabulary[index];
        }

        private void ConstructHuffmanTree()
        {
            var count = new int[_vocabulary.Count * 2 + 1];
            var code = new int[VocabularyWord.MAX_CODE_LENGTH];
            var point = new int[VocabularyWord.MAX_CODE_LENGTH];
            var binary = new int[_vocabulary.Count * 2 + 1];
            var parentNode = new int[_vocabulary.Count * 2 + 1];
            for (var a = 0; a < _vocabulary.Count; a++)
                count[a] = _vocabulary[a].GetCount();
            for (var a = _vocabulary.Count; a < _vocabulary.Count * 2; a++)
                count[a] = 1000000000;
            var pos1 = _vocabulary.Count - 1;
            var pos2 = _vocabulary.Count;
            for (var a = 0; a < _vocabulary.Count - 1; a++)
            {
                int min1I;
                if (pos1 >= 0)
                {
                    if (count[pos1] < count[pos2])
                    {
                        min1I = pos1;
                        pos1--;
                    }
                    else
                    {
                        min1I = pos2;
                        pos2++;
                    }
                }
                else
                {
                    min1I = pos2;
                    pos2++;
                }

                int min2I;
                if (pos1 >= 0)
                {
                    if (count[pos1] < count[pos2])
                    {
                        min2I = pos1;
                        pos1--;
                    }
                    else
                    {
                        min2I = pos2;
                        pos2++;
                    }
                }
                else
                {
                    min2I = pos2;
                    pos2++;
                }

                count[_vocabulary.Count + a] = count[min1I] + count[min2I];
                parentNode[min1I] = _vocabulary.Count + a;
                parentNode[min2I] = _vocabulary.Count + a;
                binary[min2I] = 1;
            }

            for (var a = 0; a < _vocabulary.Count; a++)
            {
                var b = a;
                var i = 0;
                while (true)
                {
                    code[i] = binary[b];
                    point[i] = b;
                    i++;
                    b = parentNode[b];
                    if (b == _vocabulary.Count * 2 - 2)
                        break;
                }

                _vocabulary[a].SetCodeLength(i);
                _vocabulary[a].SetPoint(0, _vocabulary.Count - 2);
                for (b = 0; b < i; b++)
                {
                    _vocabulary[a].SetCode(i - b - 1, code[b]);
                    _vocabulary[a].SetPoint(i - b, point[b] - _vocabulary.Count);
                }
            }
        }

        private void CreateUniGramTable()
        {
            double total = 0;
            _table = new int[2 * _vocabulary.Count];
            foreach (var vocabularyWord in _vocabulary) {
                total += System.Math.Pow(vocabularyWord.GetCount(), 0.75);
            }
            var i = 0;
            var d1 = System.Math.Pow(_vocabulary[i].GetCount(), 0.75) / total;
            for (int a = 0; a < 2 * _vocabulary.Count; a++)
            {
                _table[a] = i;
                if (a / (2 * _vocabulary.Count + 0.0) > d1)
                {
                    i++;
                    d1 += System.Math.Pow(_vocabulary[i].GetCount(), 0.75) / total;
                }

                if (i >= _vocabulary.Count)
                    i = _vocabulary.Count - 1;
            }
        }

        public int GetTableValue(int index)
        {
            return _table[index];
        }

        public int GetTableSize()
        {
            return _table.Length;
        }
    }
}