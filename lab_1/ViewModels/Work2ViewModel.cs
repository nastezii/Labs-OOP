using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace lab_1
{
    public class Work2ViewModel : INotifyPropertyChanged
    {
        private readonly Action<int> _publishNumber;
        private readonly Action _cancel;
        private int _selectedNumber = 1;

        public int SelectedNumber
        {
            get => _selectedNumber;
            set
            {
                var v = Math.Max(1, Math.Min(100, value));
                if (_selectedNumber == v) return;
                _selectedNumber = v;
                OnPropertyChanged();
                (OkCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public Work2ViewModel(Action<int> publishNumber, Action cancel)
        {
            _publishNumber = publishNumber ?? throw new ArgumentNullException(nameof(publishNumber));
            _cancel = cancel ?? (() => { });

            OkCommand = new RelayCommand(
                _ => _publishNumber(SelectedNumber),
                _ => SelectedNumber >= 1 && SelectedNumber <= 100
            );

            CancelCommand = new RelayCommand(_ => _cancel());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
