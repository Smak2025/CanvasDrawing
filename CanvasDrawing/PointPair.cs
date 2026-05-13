using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace CanvasDrawing
{
    public class PointPair
    {
        public Point Point1 { get; init; }
        public Point Point2 { get; init; }

        public double X1 { get => Point1.X; }
        public double X2 { get => Point2.X; }
        public double Y1 { get => Point1.Y; }
        public double Y2 { get => Point2.Y; }

        public PointPair(Point point1, Point point2)
        {
            Point1 = point1;
            Point2 = point2;
        }
    }
}
