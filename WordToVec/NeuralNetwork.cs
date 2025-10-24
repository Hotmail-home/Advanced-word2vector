using System;
using System.Collections.Generic;
using System.Linq;
using TextAnalysisSystem.Corpus;
using Dictionary.Dictionary;
using TextAnalysisSystem.Math;

namespace WordToVec
{
    public class NeuralNetwork
    {
        private readonly double[,] _wordVectors;
        private readonly double[,] _wordVectorUpdate;
        private readonly Vocabulary _vocabulary;
        private readonly WordToVecParameter _parameter;
        private readonly AbstractCorpus _corpus;
        private double[] _expTable;
        private static int EXP_TABLE_SIZE = 1000;
        private static int MAX_EXP = 6;
        private int _vectorLength;

        public NeuralNetwork(AbstractCorpus corpus, WordToVecParameter parameter)
        {
            var random = new Random(parameter.GetSeed());
            _vectorLength = parameter.GetLayerSize();
            _vocabulary = new Vocabulary(corpus);
            _parameter = parameter;
            _corpus = corpus;
            var row = _vocabulary.Size();
            _wordVectors = new double[row,_vectorLength];
            for (var i = 0; i < row; i++) {
                for (var j = 0; j < _vectorLength; j++) {
                    _wordVectors[i, j] = -0.5 + random.NextDouble();
                }
            }
            _wordVectorUpdate = new double[row,_vectorLength];
            PrepareExpTable();
        }

        public int VocabularySize(){
            return _vocabulary.Size();
        }

        private void PrepareExpTable()
        {
            _expTable = new double[EXP_TABLE_SIZE + 1];
            for (var i = 0; i < EXP_TABLE_SIZE; i++)
            {
                _expTable[i] = System.Math.Exp((i / (EXP_TABLE_SIZE + 0.0) * 2 - 1) * MAX_EXP);
                _expTable[i] = _expTable[i] / (_expTable[i] + 1);
            }
        }

        public VectorizedDictionary Train()
        {
            // Use appropriate comparator based on corpus content
            IComparer<Word> comparator;
            
            // Check if we have Arabic content
            bool hasArabic = CheckForArabicContent();
            
            if (hasArabic)
            {
                comparator = new TurkishWordComparator(); // Works better for Arabic
            }
            else
            {
                comparator = new EnglishWordComparator();
            }
            
            var result = new VectorizedDictionary(comparator);
            
            if (_parameter.IsCbow())
            {
                TrainCbow();
            }
            else
            {
                TrainSkipGram();
            }

            for (var i = 0; i < _vocabulary.Size(); i++)
            {
                var vector = new Vector(0, 0);
                for (var j = 0; j < _vectorLength; j++){
                    vector.Add(_wordVectors[i, j]);
                }
                result.AddWord(new VectorizedWord(_vocabulary.GetWord(i).GetName(), vector));
            }

            return result;
        }

        private bool CheckForArabicContent()
        {
            // Sample some words to check for Arabic content
            int sampleSize = System.Math.Min(10, _vocabulary.Size());
            for (int i = 0; i < sampleSize; i++)
            {
                var word = _vocabulary.GetWord(i).GetName();
                if (System.Text.RegularExpressions.Regex.IsMatch(word, @"[\p{IsArabic}]"))
                {
                    return true;
                }
            }
            return false;
        }

        private double CalculateG(double f, double alpha, double label)
        {
            if (f > MAX_EXP)
            {
                return (label - 1) * alpha;
            }

            if (f < -MAX_EXP)
            {
                return label * alpha;
            }

            return (label - _expTable[(int) ((f + MAX_EXP) * (EXP_TABLE_SIZE / MAX_EXP / 2))]) * alpha;
        }

        private void UpdateOutput(double[] outputUpdate, double[] outputs, int l2, double g){
            for (var j = 0; j < _vectorLength; j++){
                outputUpdate[j] += _wordVectorUpdate[l2, j] * g;
            }
            for (var j = 0; j < _vectorLength; j++){
                _wordVectorUpdate[l2, j] += outputs[j] * g;
            }
        }

        private void TrainCbow()
        {
            var iteration = new Iteration(_corpus, _parameter);
            _corpus.Open();
            var currentSentence = _corpus.GetSentence();
            var random = new Random(_parameter.GetSeed());
            var outputs = new double[_vectorLength];
            var outputUpdate = new double[_vectorLength];
            while (iteration.GetIterationCount() < _parameter.GetNumberOfIterations())
            {
                iteration.AlphaUpdate(_vocabulary.GetTotalNumberOfWords());
                var wordIndex = _vocabulary.GetPosition(currentSentence.GetWord(iteration.GetSentencePosition()));
                var currentWord = _vocabulary.GetWord(wordIndex);
                
                // Initialize arrays to zero (Array.Fill not available in .NET Framework 4.8.1)
                for (int i = 0; i < _vectorLength; i++)
                {
                    outputs[i] = 0;
                    outputUpdate[i] = 0;
                }
                
                var b = random.Next(_parameter.GetWindow());
                var cw = 0;
                int lastWordIndex;
                for (var a = b; a < _parameter.GetWindow() * 2 + 1 - b; a++)
                {
                    var c = iteration.GetSentencePosition() - _parameter.GetWindow() + a;
                    if (a != _parameter.GetWindow() && currentSentence.SafeIndex(c))
                    {
                        lastWordIndex = _vocabulary.GetPosition(currentSentence.GetWord(c));
                        for (var j = 0; j < _vectorLength; j++){
                            outputs[j] += _wordVectors[lastWordIndex, j];
                        }
                        cw++;
                    }
                }

                if (cw > 0)
                {
                    for (var j = 0; j < _vectorLength; j++){
                        outputs[j] /= cw;
                    }
                    int l2;
                    double f;
                    double g;
                    if (_parameter.IsHierarchicalSoftMax())
                    {
                        for (var d = 0; d < currentWord.GetCodeLength(); d++)
                        {
                            l2 = currentWord.GetPoint(d);
                            f = 0;
                            for (var j = 0; j < _vectorLength; j++){
                                f += outputs[j] * _wordVectorUpdate[l2, j];
                            }
                            if (f <= -MAX_EXP || f >= MAX_EXP)
                            {
                                continue;
                            }

                            f = _expTable[(int) ((f + MAX_EXP) * (EXP_TABLE_SIZE / MAX_EXP / 2))];

                            g = (1 - currentWord.GetCode(d) - f) * iteration.GetAlpha();
                            UpdateOutput(outputUpdate, outputs, l2, g);
                        }
                    }
                    else
                    {
                        for (var d = 0; d < _parameter.GetNegativeSamplingSize() + 1; d++)
                        {
                            int target;
                            int label;
                            if (d == 0)
                            {
                                target = wordIndex;
                                label = 1;
                            }
                            else
                            {
                                target = _vocabulary.GetTableValue(random.Next(_vocabulary.GetTableSize()));
                                if (target == 0)
                                    target = random.Next(_vocabulary.Size() - 1) + 1;
                                if (target == wordIndex)
                                    continue;
                                label = 0;
                            }

                            l2 = target;
                            f = 0;
                            for (var j = 0; j < _vectorLength; j++){
                                f += outputs[j] * _wordVectorUpdate[l2, j];
                            }
                            g = CalculateG(f, iteration.GetAlpha(), label);
                            UpdateOutput(outputUpdate, outputs, l2, g);
                        }
                    }

                    for (var a = b; a < _parameter.GetWindow() * 2 + 1 - b; a++)
                    {
                        var c = iteration.GetSentencePosition() - _parameter.GetWindow() + a;
                        if (a != _parameter.GetWindow() && currentSentence.SafeIndex(c))
                        {
                            lastWordIndex = _vocabulary.GetPosition(currentSentence.GetWord(c));
                            for (var j = 0; j < _vectorLength; j++){
                                _wordVectors[lastWordIndex, j] += outputUpdate[j];
                            }
                        }
                    }
                }

                currentSentence = iteration.SentenceUpdate(currentSentence);
            }
            _corpus.Close();
        }

        private void TrainSkipGram()
        {
            var iteration = new Iteration(_corpus, _parameter);
            _corpus.Open();
            var currentSentence = _corpus.GetSentence();
            var random = new Random(_parameter.GetSeed());
            var outputUpdate = new double[_vectorLength];
            while (iteration.GetIterationCount() < _parameter.GetNumberOfIterations())
            {
                iteration.AlphaUpdate(_vocabulary.GetTotalNumberOfWords());
                var wordIndex = _vocabulary.GetPosition(currentSentence.GetWord(iteration.GetSentencePosition()));
                var currentWord = _vocabulary.GetWord(wordIndex);
                
                // Initialize array to zero (Array.Fill not available in .NET Framework 4.8.1)
                for (int i = 0; i < _vectorLength; i++)
                {
                    outputUpdate[i] = 0;
                }
                
                var b = random.Next(_parameter.GetWindow());
                for (var a = b; a < _parameter.GetWindow() * 2 + 1 - b; a++)
                {
                    var c = iteration.GetSentencePosition() - _parameter.GetWindow() + a;
                    if (a != _parameter.GetWindow() && currentSentence.SafeIndex(c))
                    {
                        var lastWordIndex = _vocabulary.GetPosition(currentSentence.GetWord(c));
                        var l1 = lastWordIndex;
                        
                        // Initialize array to zero
                        for (int i = 0; i < _vectorLength; i++)
                        {
                            outputUpdate[i] = 0;
                        }
                        
                        int l2;
                        double f;
                        double g;
                        if (_parameter.IsHierarchicalSoftMax())
                        {
                            for (int d = 0; d < currentWord.GetCodeLength(); d++)
                            {
                                l2 = currentWord.GetPoint(d);
                                f = 0;
                                for (var j = 0; j < _vectorLength; j++)
                                {
                                    f += _wordVectors[l1, j] * _wordVectorUpdate[l2, j];
                                }
                                if (f <= -MAX_EXP || f >= MAX_EXP)
                                {
                                    continue;
                                }
                                else
                                {
                                    f = _expTable[(int) ((f + MAX_EXP) * (EXP_TABLE_SIZE / MAX_EXP / 2))];
                                }

                                g = (1 - currentWord.GetCode(d) - f) * iteration.GetAlpha();
                                for (var j = 0; j < _vectorLength; j++){
                                    outputUpdate[j] += _wordVectorUpdate[l2, j] * g;
                                }
                                for (var j = 0; j < _vectorLength; j++){
                                    _wordVectorUpdate[l2, j] += _wordVectors[l1, j] * g;
                                }
                            }
                        }
                        else
                        {
                            for (var d = 0; d < _parameter.GetNegativeSamplingSize() + 1; d++)
                            {
                                int target;
                                int label;
                                if (d == 0)
                                {
                                    target = wordIndex;
                                    label = 1;
                                }
                                else
                                {
                                    target = _vocabulary.GetTableValue(random.Next(_vocabulary.GetTableSize()));
                                    if (target == 0)
                                        target = random.Next(_vocabulary.Size() - 1) + 1;
                                    if (target == wordIndex)
                                        continue;
                                    label = 0;
                                }

                                l2 = target;
                                f = 0;
                                for (var j = 0; j < _vectorLength; j++)
                                {
                                    f += _wordVectors[l1, j] * _wordVectorUpdate[l2, j];
                                }
                                g = CalculateG(f, iteration.GetAlpha(), label);
                                for (var j = 0; j < _vectorLength; j++){
                                    outputUpdate[j] += _wordVectorUpdate[l2, j] * g;
                                }
                                for (var j = 0; j < _vectorLength; j++){
                                    _wordVectorUpdate[l2, j] += _wordVectors[l1, j] * g;
                                }
                            }
                        }

                        for (var j = 0; j < _vectorLength; j++){
                            _wordVectors[l1, j] += outputUpdate[j];
                        }
                    }
                }

                currentSentence = iteration.SentenceUpdate(currentSentence);
            }
            _corpus.Close();
        }
    }
}