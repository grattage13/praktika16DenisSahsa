using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace praktika16DenisSahsa
{
    public class Score
    {
        private string[] _subjects = new string[10];
        private int[] _grades = new int[10];
        private int _count = 0;

        public int this[string subject]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_subjects[i] == subject)
                        return _grades[i];
                }
                return 0;
            }
            set
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_subjects[i] == subject)
                    {
                        _grades[i] = value;
                        return;
                    }
                }

                if (_count < _subjects.Length)
                {
                    _subjects[_count] = subject;
                    _grades[_count] = value;
                    _count++;
                }
            }
        }
        public override string ToString()
        {
            System.Text.StringBuilder result = new System.Text.StringBuilder();
            for (int i = 0; i < _count; i++)
            {
                if (i > 0)
                    result.Append("; ");
                result.AppendFormat("{0}: {1}", _subjects[i], _grades[i]);
            }
            return result.ToString();
        }
    }
}