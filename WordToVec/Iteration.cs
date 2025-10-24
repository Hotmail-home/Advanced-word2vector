using System;
using TextAnalysisSystem.Corpus;

namespace WordToVec
{
    public class Iteration
    {
        private int _wordCount, _lastWordCount, _wordCountActual;
        private int _iterationCount;
        private int _sentencePosition;
        private readonly double _startingAlpha;
        private double _alpha;
        public readonly AbstractCorpus corpus;
        private readonly WordToVecParameter _wordToVecParameter;

        public Iteration(AbstractCorpus corpus, WordToVecParameter wordToVecParameter)
        {
            this.corpus = corpus;
            _wordToVecParameter = wordToVecParameter;
            _startingAlpha = wordToVecParameter.GetAlpha();
            _alpha = wordToVecParameter.GetAlpha();
        }

        public double GetAlpha()
        {
            return _alpha;
        }

        public int GetIterationCount()
        {
            return _iterationCount;
        }

        public int GetSentencePosition()
        {
            return _sentencePosition;
        }

        public void AlphaUpdate(int totalNumberOfWords)
        {
            if (_wordCount - _lastWordCount > 10000)
            {
                _wordCountActual += _wordCount - _lastWordCount;
                _lastWordCount = _wordCount;
                _alpha = _startingAlpha * (1 - _wordCountActual /
                    (_wordToVecParameter.GetNumberOfIterations() * totalNumberOfWords + 1.0));
                if (_alpha < _startingAlpha * 0.0001)
                    _alpha = _startingAlpha * 0.0001;
            }
        }

        public Sentence SentenceUpdate(Sentence currentSentence)
        {
            _sentencePosition++;
            if (_sentencePosition >= currentSentence.WordCount())
            {
                _wordCount += currentSentence.WordCount();
                _sentencePosition = 0;
                var sentence = corpus.GetSentence();
                if (sentence == null)
                {
                    _iterationCount++;
                    Console.WriteLine("Iteration " + _iterationCount);
                    _wordCount = 0;
                    _lastWordCount = 0;
                    corpus.Close();
                    corpus.Open();
                    sentence = corpus.GetSentence();
                }

                return sentence;
            }

            return currentSentence;
        }
    }
}