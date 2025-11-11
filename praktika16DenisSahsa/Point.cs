using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika16DenisSahsa
{
    internal class Point
    {
        public int X;
        public int Y;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
        public static Point operator +(Point a, Point b)
        {
            int finalX = a.X + b.X;
            int finalY = a.Y + b.Y;
            return new Point(finalX, finalY);
        }
        public static Point operator -(Point a, Point b)
        {
            int finalyX = a.X - b.X;
            int finalyY = a.Y - b.Y;
            return new Point(finalyX, finalyY);
        }
        public override string ToString()
        {
            return $"{X}, {Y}";
        }
    }
}
