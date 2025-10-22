using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace lab_2
{
    public abstract class Shape : INotifyPropertyChanged
    {
        private Brush _stroke = Brushes.Black;
        private double _strokeThickness = 1.0;
        private Brush _fill = Brushes.Transparent;

        public Brush Stroke
        {
            get => _stroke;
            set { if (_stroke == value) return; _stroke = value; OnPropertyChanged(); }
        }

        public double StrokeThickness
        {
            get => _strokeThickness;
            set { if (_strokeThickness == value) return; _strokeThickness = value; OnPropertyChanged(); }
        }

        public Brush Fill
        {
            get => _fill;
            set { if (_fill == value) return; _fill = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
