using System;
using System.Windows.Input;

namespace kursach.Commands
{
    public class RelayCommand : ICommand
    {
        private Action<object> _execute; //ссылка на метод
        private Func<object, bool> _canExecute; // можно ли сделать

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            if (execute == null)
            {
                throw new ArgumentNullException(nameof(execute));// сообщение об ошибке 
            }

            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            if (_canExecute == null) // доступ к кнопкам
            {
                return true;
            }

            return _canExecute(parameter); // проверка
        }

        public void Execute(object parameter)
        {
            _execute(parameter); // запуск метода
        }

        public event EventHandler CanExecuteChanged // проверка доступности кнопок
        {
            add
            {
                CommandManager.RequerySuggested += value; // подписка на событие
            }
            remove
            {
                CommandManager.RequerySuggested -= value; // отписка от события
            }
        }
    }
}