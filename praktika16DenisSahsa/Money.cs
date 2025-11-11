using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika16DenisSahsa
{
    internal class Money
    {
        public int Rubles { get; }
        public int Kopeks { get; }

        public Money(int rubles, int kopeks = 0)
        {
            Rubles = rubles + kopeks / 100;
            Kopeks = kopeks % 100;
        }
        public static Money operator +(Money a, Money b)
        {
            int totalKopeks = a.Kopeks + b.Kopeks;
            int extraRubles = totalKopeks / 100;
            int kopeks = totalKopeks % 100;
            return new Money(a.Rubles + b.Rubles + extraRubles, kopeks);
        }
        public static bool operator ==(Money a, Money b)
        {
            return a.Rubles == b.Rubles && a.Kopeks == b.Kopeks;
        }
        public static bool operator !=(Money a, Money b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Money other)
                return this == other;
            return false;
        }
        public override int GetHashCode()
        {
            return Rubles.GetHashCode() ^ Kopeks.GetHashCode();
        }
        public override string ToString()
        {
            return $"{Rubles} руб {Kopeks:00} коп";
        }
    }
}
