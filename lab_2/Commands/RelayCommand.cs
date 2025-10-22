using System;
using System.Windows.Input;

namespace lab_2
{
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _exec;
        private readonly Func<T, bool> _can;

        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            if (execute == null) throw new ArgumentNullException(nameof(execute));
            _exec = execute;
            _can = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _can == null || _can((T)parameter);
        }

        public void Execute(object parameter)
        {
            _exec((T)parameter);
        }

        public event EventHandler CanExecuteChanged;
        public void RaiseCanExecuteChanged()
        {
            var h = CanExecuteChanged;
            if (h != null) h(this, EventArgs.Empty);
        }
    }
}
