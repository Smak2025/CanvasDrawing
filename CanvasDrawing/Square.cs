using System.Windows.Media;

namespace CanvasDrawing
{
    public class Square : AShape
    {
        public Square(
            double x,
            double y,
            double size,
            Brush? fill = null,
            Brush? stroke = null,
            double? strokeThickness = null
        ) : base(x, y, size, fill, stroke, strokeThickness) { }
    }
}
