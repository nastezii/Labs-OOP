using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Media;

namespace lab_2
{
    public class EditorViewModel : INotifyPropertyChanged
    {
        public const int MaxShapes = 100; 

        private readonly ObservableCollection<Shape> _shapes = new ObservableCollection<Shape>();
        public ObservableCollection<Shape> Shapes { get { return _shapes; } }

        private readonly ObservableCollection<Shape> _previewItems = new ObservableCollection<Shape>();
        public ObservableCollection<Shape> PreviewItems { get { return _previewItems; } }

        private double _x0, _y0;
        private bool _isDragging;

        public event PropertyChangedEventHandler PropertyChanged;

        public EditorViewModel(){}

        public void BeginDraw(ShapesEnum tool, double x, double y)
        {
            _previewItems.Clear();
            _x0 = x; _y0 = y;

            switch (tool)
            {
                case ShapesEnum.Point:
                    _previewItems.Add(new Point
                    {
                        Left = x,
                        Top = y,
                        Size = 3.0,
                        Stroke = Brushes.Blue,
                        Fill = Brushes.Blue
                    });
                    _isDragging = false;
                    break;

                case ShapesEnum.Line:
                    _previewItems.Add(new Line
                    {
                        X1 = x,
                        Y1 = y,
                        X2 = x,
                        Y2 = y,
                        Stroke = Brushes.Blue,
                        StrokeThickness = 1.0
                    });
                    _isDragging = true;
                    break;

                case ShapesEnum.Rectangle:
                    _previewItems.Add(new Rect
                    {
                        Left = x,
                        Top = y,
                        Width = 0,
                        Height = 0,
                        Stroke = Brushes.Blue,
                        StrokeThickness = 1.0,
                        Fill = Brushes.Transparent
                    });
                    _isDragging = true;
                    break;

                case ShapesEnum.Ellipse:
                    _previewItems.Add(new Ellipse
                    {
                        Left = x,
                        Top = y,
                        Width = 0,
                        Height = 0,
                        Stroke = Brushes.Blue,
                        StrokeThickness = 1.0,
                        Fill = Brushes.Transparent
                    });
                    _isDragging = true;
                    break;
            }
        }

        public void CommitDraw(ShapesEnum tool)
        {
            if (_previewItems.Count == 0) { _isDragging = false; return; }

            Shape fin = _previewItems[0];

            switch (tool)
            {
                case ShapesEnum.Rectangle:
                    fin.Stroke = Brushes.Black;
                    fin.Fill = Brushes.Yellow;     
                    break;

                case ShapesEnum.Ellipse:
                    fin.Stroke = Brushes.Black;
                    fin.Fill = Brushes.Transparent; 
                    break;

                case ShapesEnum.Point:
                case ShapesEnum.Line:
                    fin.Stroke = Brushes.Black;
                    break;
            }

            if (_shapes.Count < MaxShapes)
                _shapes.Add(fin);

            _previewItems.Clear();
            _isDragging = false;
        }

        public void UpdateDraw(ShapesEnum tool, double x, double y)
        {
            if (_previewItems.Count == 0) return;

            switch (tool)
            {
                case ShapesEnum.Point:
                    break;

                case ShapesEnum.Line:
                    Line ln = (Line)_previewItems[0];
                    ln.X2 = x; ln.Y2 = y;
                    break;

                case ShapesEnum.Rectangle:
                    Rect rx = (Rect)_previewItems[0];
                    rx.Left = System.Math.Min(_x0, x);
                    rx.Top = System.Math.Min(_y0, y);
                    rx.Width = System.Math.Abs(x - _x0);
                    rx.Height = System.Math.Abs(y - _y0);
                    break;

                case ShapesEnum.Ellipse:
                    Ellipse ex = (Ellipse)_previewItems[0];
                    double w = System.Math.Abs(x - _x0) * 2.0;
                    double h = System.Math.Abs(y - _y0) * 2.0;
                    ex.Left = _x0 - w / 2.0;
                    ex.Top = _y0 - h / 2.0;
                    ex.Width = w;
                    ex.Height = h;
                    break;
            }
        }
    }
}
