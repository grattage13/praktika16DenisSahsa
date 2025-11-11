using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika16DenisSahsa
{
    internal class Vector
    {
        private double[] _components;

        public Vector(params double[] components)
        {
            _components = components;
        }

        public double this[int index]
        {
            get
            {
                if (index >= 0 && index < _components.Length)
                    return _components[index];
                return 0;
            }
            set
            {
                if (index >= 0 && index < _components.Length)
                    _components[index] = value;
            }
        }
        public static double operator *(Vector a, Vector b)
        {
            if (a._components.Length != b._components.Length)
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
            }

            double result = 0;
            for (int i = 0; i < a._components.Length; i++)
            {
                result += a[i] * b[i];
            }
            return result;
        }

        public override string ToString()
        {
            return "[" + string.Join(", ", _components) + "]";
        }
    }
}
