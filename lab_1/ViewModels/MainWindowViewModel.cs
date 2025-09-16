using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace lab_1
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly IWindowNavigator _windowNavigator = new WindowNavigator();

        private Window _work1Window;
        private Window _work2Window;

        private string _mainText;    
        private int? _mainNumber;    

        public string MainText
        {
            get => _mainText;
            set
            {
                if (_mainText == value) return;
                _mainText = value;
                OnPropertyChanged();
            }
        }

        public int? MainNumber
        {
            get => _mainNumber;
            set
            {
                if (_mainNumber == value) return;
                _mainNumber = value;
                OnPropertyChanged();
            }
        }

        public ICommand Work1Command { get; }
        public ICommand Work2Command { get; }

        public MainWindowViewModel()
        {
            Work1Command = new RelayCommand(_ => OpenWork1());
            Work2Command = new RelayCommand(_ => OpenWork2());
        }

        private void OpenWork1()
        {
            if (_work1Window == null)
            {
                var vm = new Work1ViewModel(text => MainText = text);

                _work1Window = new Work1Window
                {
                    Owner = Application.Current?.MainWindow,
                    DataContext = vm
                };

                _work1Window.Closed += (_, __) => _work1Window = null;
            }

            _windowNavigator.ShowWindow(_work1Window);
        }

        private void OpenWork2()
        {
            if (_work2Window == null)
            {
                var vm = new Work2ViewModel(n => MainNumber = n);

                _work2Window = new Work2Window
                {
                    Owner = Application.Current?.MainWindow,
                    DataContext = vm
                };

                _work2Window.Closed += (_, __) => _work2Window = null;
            }

            _windowNavigator.ShowWindow(_work2Window);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
