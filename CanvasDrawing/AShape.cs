using System.Windows.Media;

namespace CanvasDrawing
{
    public abstract class AShape
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Size { get; set; }
        public Brush Fill { get; set; }
        public Brush Stroke { get; set; }
        public double StrokeThickness { get; set; }
        public AShape(
            double x, 
            double y, 
            double size, 
            Brush? fill = null, 
            Brush? stroke = null, 
            double? strokeThickness = null)
        {
            var rnd = new Random();
            X = x;
            Y = y;
            Size = size;

            Fill = fill ?? new SolidColorBrush(Color.FromArgb(
                (byte)rnd.Next(256),
                (byte)rnd.Next(256),
                (byte)rnd.Next(256),
                (byte)rnd.Next(256)
            ));
            Stroke = stroke ?? new SolidColorBrush(Color.FromArgb(
                (byte)rnd.Next(256),
                (byte)rnd.Next(256),
                (byte)rnd.Next(256),
                (byte)rnd.Next(256)
            )); ;
            StrokeThickness = strokeThickness ?? 1 + rnd.NextDouble() * 7;
        }
    }
}
