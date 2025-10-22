
namespace lab_2
{
    public sealed class Point : Shape
    {
        private double _left, _top, _size = 2.0;
        public double Left { get => _left; set { if (_left == value) return; _left = value; OnPropertyChanged(); } }
        public double Top { get => _top; set { if (_top == value) return; _top = value; OnPropertyChanged(); } }
        public double Size { get => _size; set { if (_size == value) return; _size = value; OnPropertyChanged(); } }
    }
}
