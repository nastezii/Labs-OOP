using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace lab_1
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private object _currentViewModel; 
        private string _mainText;
        private int? _mainNumber;

        private string _menuHeader;
        private bool _isHome = true, _isWork1, _isWork2;

        public string MainText
        {
            get => _mainText;
            set { if (_mainText == value) return; _mainText = value; OnPropertyChanged(); }
        }

        public int? MainNumber
        {
            get => _mainNumber;
            set { if (_mainNumber == value) return; _mainNumber = value; OnPropertyChanged(); }
        }

        public object CurrentViewModel
        {
            get => _currentViewModel;
            private set { if (_currentViewModel == value) return; _currentViewModel = value; OnPropertyChanged(); }
        }

        public string MenuHeader
        {
            get => _menuHeader;
            private set { if (_menuHeader == value) return; _menuHeader = value; OnPropertyChanged(); }
        }

        public bool IsHome { get => _isHome; private set { if (_isHome == value) return; _isHome = value; OnPropertyChanged(); } }
        public bool IsWork1 { get => _isWork1; private set { if (_isWork1 == value) return; _isWork1 = value; OnPropertyChanged(); } }
        public bool IsWork2 { get => _isWork2; private set { if (_isWork2 == value) return; _isWork2 = value; OnPropertyChanged(); } }

        public ICommand MenuHomeCommand { get; }
        public ICommand MenuWork1Command { get; }
        public ICommand MenuWork2Command { get; }

        public MainWindowViewModel()
        {
            MenuHomeCommand = new RelayCommand(_ => ShowMenu());
            MenuWork1Command = new RelayCommand(_ => ShowWork1());
            MenuWork2Command = new RelayCommand(_ => ShowWork2());

            ShowMenu();
        }

        private void Mark(string header, bool home, bool w1, bool w2)
        {
            MenuHeader = header;
            IsHome = home;
            IsWork1 = w1;
            IsWork2 = w2;
        }

        private void ShowMenu()
        {
            CurrentViewModel = new MainMenuViewModel(this);
            Mark("Home", home: true, w1: false, w2: false);
        }

        private void ShowWork1()
        {
            CurrentViewModel = new Work1ViewModel(
                publishText: text => { MainText = text; ShowMenu(); },
                cancel: () => ShowMenu()
            );
            Mark("Work 1", home: false, w1: true, w2: false);
        }

        private void ShowWork2()
        {
            CurrentViewModel = new Work2ViewModel(
                publishNumber: n => { MainNumber = n; ShowMenu(); },
                cancel: () => ShowMenu()
            );
            Mark("Work 2", home: false, w1: false, w2: true);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
