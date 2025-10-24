using System;
using System.Collections.Generic;

namespace TextAnalysisSystem.Math
{
    public class Vector
    {
        private readonly List<double> _values;

        public Vector(int size, double defaultValue)
        {
            _values = new List<double>();
            for (int i = 0; i < size; i++)
            {
                _values.Add(defaultValue);
            }
        }

        public Vector(List<double> values)
        {
            _values = new List<double>(values);
        }

        public void Add(double value)
        {
            _values.Add(value);
        }

        public double GetValue(int index)
        {
            if (index >= 0 && index < _values.Count)
            {
                return _values[index];
            }
            return 0;
        }

        public void SetValue(int index, double value)
        {
            if (index >= 0 && index < _values.Count)
            {
                _values[index] = value;
            }
        }

        public int Size()
        {
            return _values.Count;
        }

        public double CosineSimilarity(Vector other)
        {
            if (_values.Count != other._values.Count)
            {
                return 0;
            }

            double dotProduct = 0;
            double norm1 = 0;
            double norm2 = 0;

            for (int i = 0; i < _values.Count; i++)
            {
                dotProduct += _values[i] * other._values[i];
                norm1 += _values[i] * _values[i];
                norm2 += other._values[i] * other._values[i];
            }

            if (norm1 == 0 || norm2 == 0)
            {
                return 0;
            }

            return dotProduct / (System.Math.Sqrt(norm1) * System.Math.Sqrt(norm2));
        }

        public Vector Add(Vector other)
        {
            if (_values.Count != other._values.Count)
            {
                return new Vector(0, 0);
            }

            var result = new Vector(_values.Count, 0);
            for (int i = 0; i < _values.Count; i++)
            {
                result.SetValue(i, _values[i] + other._values[i]);
            }

            return result;
        }

        public Vector Subtract(Vector other)
        {
            if (_values.Count != other._values.Count)
            {
                return new Vector(0, 0);
            }

            var result = new Vector(_values.Count, 0);
            for (int i = 0; i < _values.Count; i++)
            {
                result.SetValue(i, _values[i] - other._values[i]);
            }

            return result;
        }

        public double DotProduct(Vector other)
        {
            if (_values.Count != other._values.Count)
            {
                return 0;
            }

            double result = 0;
            for (int i = 0; i < _values.Count; i++)
            {
                result += _values[i] * other._values[i];
            }

            return result;
        }

        public double Norm()
        {
            double sum = 0;
            for (int i = 0; i < _values.Count; i++)
            {
                sum += _values[i] * _values[i];
            }
            return System.Math.Sqrt(sum);
        }

        public Vector Normalize()
        {
            double norm = Norm();
            if (norm == 0)
            {
                return new Vector(_values.Count, 0);
            }

            var result = new Vector(_values.Count, 0);
            for (int i = 0; i < _values.Count; i++)
            {
                result.SetValue(i, _values[i] / norm);
            }

            return result;
        }

        public override string ToString()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("[");
            for (int i = 0; i < _values.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(_values[i].ToString("F4"));
            }
            sb.Append("]");
            return sb.ToString();
        }
    }
}