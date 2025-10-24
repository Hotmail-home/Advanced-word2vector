using System;
using System.Collections.Generic;

namespace Dictionary.Dictionary
{
    public class Word : IComparable<Word>
    {
        private readonly string _name;

        public Word(string name)
        {
            _name = name;
        }

        public string GetName()
        {
            return _name;
        }

        public int CompareTo(Word other)
        {
            return string.Compare(_name, other._name, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            if (obj is Word other)
            {
                return _name.Equals(other._name);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return _name.GetHashCode();
        }

        public override string ToString()
        {
            return _name;
        }
    }

    public class TurkishWordComparator : IComparer<Word>
    {
        public int Compare(Word x, Word y)
        {
            return string.Compare(x.GetName(), y.GetName(), StringComparison.Ordinal);
        }
    }

    public class EnglishWordComparator : IComparer<Word>
    {
        public int Compare(Word x, Word y)
        {
            return string.Compare(x.GetName(), y.GetName(), StringComparison.OrdinalIgnoreCase);
        }
    }
}