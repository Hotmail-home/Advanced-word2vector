using System;
using Dictionary.Dictionary;

namespace WordToVec
{
    public class VocabularyWord : Word, IComparable
    {
        private readonly int _count;
        private readonly int[] _code;
        private readonly int[] _point;
        public static int MAX_CODE_LENGTH = 40;
        private int _codeLength;

        public VocabularyWord(string name, int count) : base(name)
        {
            this._count = count;
            _code = new int[MAX_CODE_LENGTH];
            _point = new int[MAX_CODE_LENGTH];
            _codeLength = 0;
        }

        public int CompareTo(object o)
        {
            var word = (VocabularyWord) o;
            return -word._count.CompareTo(_count);
        }

        public int GetCount()
        {
            return _count;
        }

        public void SetCodeLength(int codeLength)
        {
            this._codeLength = codeLength;
        }

        public void SetCode(int index, int value)
        {
            _code[index] = value;
        }

        public void SetPoint(int index, int value)
        {
            _point[index] = value;
        }

        public int GetCodeLength()
        {
            return _codeLength;
        }

        public int GetPoint(int index)
        {
            return _point[index];
        }

        public int GetCode(int index)
        {
            return _code[index];
        }
    }
}