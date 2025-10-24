namespace WordToVec
{
    public class WordToVecParameter
    {
        private int _layerSize = 100;
        private bool _cbow = true;
        private double _alpha = 0.025;
        private int _window = 5;
        private bool _hierarchicalSoftMax;
        private int _negativeSamplingSize = 5;
        private int _numberOfIterations = 2;
        private int _seed = 1;

        public WordToVecParameter()
        {
        }

        public int GetLayerSize()
        {
            return _layerSize;
        }

        public bool IsCbow()
        {
            return _cbow;
        }

        public double GetAlpha()
        {
            return _alpha;
        }

        public int GetWindow()
        {
            return _window;
        }

        public bool IsHierarchicalSoftMax()
        {
            return _hierarchicalSoftMax;
        }

        public int GetNegativeSamplingSize()
        {
            return _negativeSamplingSize;
        }

        public int GetNumberOfIterations()
        {
            return _numberOfIterations;
        }

        public int GetSeed()
        {
            return _seed;
        }

        public void SetLayerSize(int layerSize)
        {
            this._layerSize = layerSize;
        }

        public void SetCbow(bool cbow)
        {
            this._cbow = cbow;
        }

        public void SetAlpha(double alpha)
        {
            this._alpha = alpha;
        }

        public void SetWindow(int window)
        {
            this._window = window;
        }

        public void SetHierarchicalSoftMax(bool hierarchicalSoftMax)
        {
            this._hierarchicalSoftMax = hierarchicalSoftMax;
        }

        public void SetNegativeSamplingSize(int negativeSamplingSize)
        {
            this._negativeSamplingSize = negativeSamplingSize;
        }

        public void SetNumberOfIterations(int numberOfIterations)
        {
            this._numberOfIterations = numberOfIterations;
        }
        
        public void SetSeed(int seed)
        {
            this._seed = seed;
        }
    }
}