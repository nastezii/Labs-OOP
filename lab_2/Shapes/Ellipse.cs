
namespace lab_2
{
    public sealed class Ellipse : Shape
    {
        private double _left, _top, _width, _height;
        public double Left { get => _left; set { if (_left == value) return; _left = value; OnPropertyChanged(); } }
        public double Top { get => _top; set { if (_top == value) return; _top = value; OnPropertyChanged(); } }
        public double Width { get => _width; set { if (_width == value) return; _width = value; OnPropertyChanged(); } }
        public double Height { get => _height; set { if (_height == value) return; _height = value; OnPropertyChanged(); } }
    }
}
