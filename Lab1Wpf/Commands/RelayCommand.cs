using System;
using System.Windows.Input;

namespace Lab1Wpf.Commands
{
    // Реализация ICommand (паттерн Команда)
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        // Проверяет, можно ли выполнить команду (например, активна ли кнопка)
        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;

        // Само действие
        public void Execute(object parameter) => _execute(parameter);

        // Событие, которое заставляет WPF перепроверить CanExecute
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}