using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace lab_1
{
    public class Work1ViewModel : INotifyPropertyChanged
    {
        private readonly Action<string> _publishText;
        private string _inputText;

        public string InputText
        {
            get => _inputText;
            set
            {
                if (_inputText == value) return;
                _inputText = value;
                OnPropertyChanged();
                (OkCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public Work1ViewModel(Action<string> publishText)
        {
            _publishText = publishText ?? throw new ArgumentNullException(nameof(publishText));

            OkCommand = new RelayCommand(
                p => { _publishText(InputText); (p as Window)?.Close(); },
                _ => !string.IsNullOrWhiteSpace(InputText)
            );

            CancelCommand = new RelayCommand(p => (p as Window)?.Close());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
