using System;

namespace OopBasics
{
    public class Point2D
    {
        private double _x;
        private double _y;
        private static int _count = 0;

        public double X
        {
            get { return _x; }
            set { _x = value; }
        }

        public double Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public static int Count
        {
            get { return _count; }
        }

        public Point2D()
        {
            _x = 0;
            _y = 0;
            _count++;
        }

        public Point2D(double x, double y)
        {
            _x = x;
            _y = y;
            _count++;
        }

        public Point2D(Point2D other)
        {
            _x = other._x;
            _y = other._y;
            _count++;
        }

        public double DistanceTo(Point2D other)
        {
            double dx = other._x - _x;
            double dy = other._y - _y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public Point2D Midpoint(Point2D other)
        {
            double midX = (_x + other._x) / 2;
            double midY = (_y + other._y) / 2;
            return new Point2D(midX, midY);
        }

        public bool IsOrigin()
        {
            return _x == 0 && _y == 0;
        }

        public static double Distance(Point2D a, Point2D b)
        {
            return a.DistanceTo(b);
        }

        public override string ToString()
        {
            return $"({_x:F2}; {_y:F2})";
        }

        ~Point2D()
        {
            _count--;
        }
    }
}