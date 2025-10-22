using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace lab_1
{
    public class Work1ViewModel : INotifyPropertyChanged
    {
        private readonly Action<string> _publishText;
        private readonly Action _cancel;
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

        public Work1ViewModel(Action<string> publishText, Action cancel)
        {
            _publishText = publishText ?? throw new ArgumentNullException(nameof(publishText));
            _cancel = cancel ?? (() => { });

            OkCommand = new RelayCommand(
                _ => _publishText(InputText),
                _ => !string.IsNullOrWhiteSpace(InputText)
            );

            CancelCommand = new RelayCommand(_ => _cancel());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
