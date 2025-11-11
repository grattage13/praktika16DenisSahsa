using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika16DenisSahsa
{
    internal class Time
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public Time(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
            Normalize();
        }
        private void Normalize()
        {
            if (Seconds >= 60)
            {
                Minutes += Seconds / 60;
                Seconds %= 60;
            }
            if (Minutes >= 60)
            {
                Hours += Minutes / 60;
                Minutes %= 60;
            }
            if (Hours >= 24)
            {
                Hours %= 24;
            }
        }
        public static bool operator >(Time a, Time b)
        {
            if (a.Hours != b.Hours)
                return a.Hours > b.Hours;
            if (a.Minutes != b.Minutes)
                return a.Minutes > b.Minutes;
            return a.Seconds > b.Seconds;
        }
        public static bool operator <(Time a, Time b)
        {
            return !(a > b) && !(a == b);
        }
        public static bool operator ==(Time a, Time b)
        {
            if (ReferenceEquals(a, b)) return true;
            if ((object)a == null || (object)b == null) return false;

            return a.Hours == b.Hours && a.Minutes == b.Minutes && a.Seconds == b.Seconds;
        }
        public static bool operator !=(Time a, Time b)
        {
            return !(a == b);
        }
        public int this[int index] 
        {
            get
            {
                switch (index)
                {
                    case 0: return Hours;
                    case 1: return Minutes;
                    case 2: return Seconds;
                    default: return 0;
                }
            }
            set
            {
                switch (index)
                {
                    case 0:
                        Hours = value;
                        break;
                    case 1:
                        Minutes = value;
                        break;
                    case 2:
                        Seconds = value;
                        break;
                }
                Normalize();
            }
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Time other = (Time)obj;
            return this == other;
        }

        public override int GetHashCode()
        {
            return Hours.GetHashCode() ^ Minutes.GetHashCode() ^ Seconds.GetHashCode();
        }

        public override string ToString()
        {
            return string.Format("{0:D2}:{1:D2}:{2:D2}", Hours, Minutes, Seconds);
        }
    }
}
