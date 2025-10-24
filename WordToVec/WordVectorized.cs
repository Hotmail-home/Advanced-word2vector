using Dictionary.Dictionary;
using TextAnalysisSystem.Math;

namespace WordToVec
{
    public class VectorizedWord : Word
    {
        private readonly Vector _vector;

        public VectorizedWord(string name, Vector vector) : base(name)
        {
            _vector = vector;
        }

        public Vector GetVector()
        {
            return _vector;
        }
    }
}