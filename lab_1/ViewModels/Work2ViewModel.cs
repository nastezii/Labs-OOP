using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace lab_1
{
    public class Work2ViewModel : INotifyPropertyChanged
    {
        private readonly Action<int> _publishNumber;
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

        public Work2ViewModel(Action<int> publishNumber)
        {
            _publishNumber = publishNumber ?? throw new ArgumentNullException(nameof(publishNumber));

            OkCommand = new RelayCommand(
                p => { _publishNumber(SelectedNumber); (p as Window)?.Close(); },
                _ => SelectedNumber >= 1 && SelectedNumber <= 100
            );

            CancelCommand = new RelayCommand(p => (p as Window)?.Close());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
