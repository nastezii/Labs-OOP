using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace lab_2
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private ShapesEnum _selectedTool = ShapesEnum.Point;
        public ShapesEnum SelectedTool
        {
            get { return _selectedTool; }
            set { if (_selectedTool == value) return; _selectedTool = value; OnPropertyChanged(); }
        }

        public EditorViewModel Editor { get; private set; }

        public ICommand SelectToolCommand { get; private set; }

        public MainWindowViewModel()
        {
            Editor = new EditorViewModel();
            SelectToolCommand = new RelayCommand<object>(p =>
            {
                var tool = p as ShapesEnum?;
                if (tool.HasValue) SelectedTool = tool.Value;
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            var h = PropertyChanged;
            if (h != null) h(this, new PropertyChangedEventArgs(name));
        }
    }
}
