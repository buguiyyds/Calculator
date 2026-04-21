using System.Collections.Generic;

namespace SimpleCalculatorBehavioral.Behavior
{
    /// <summary>
    /// Инициатор команд.
    /// Выполняет команды и хранит историю для отмены последней операции.
    /// </summary>
    public class OperationCommandInvoker
    {
        private readonly Stack<ICalculatorOperationCommand> _history = new Stack<ICalculatorOperationCommand>();

        public bool CanUndo
        {
            get { return _history.Count > 0; }
        }

        public double ExecuteCommand(ICalculatorOperationCommand command)
        {
            double result = command.Execute();
            _history.Push(command);
            return result;
        }

        public ICalculatorOperationCommand UndoLastCommand()
        {
            if (_history.Count == 0)
            {
                return null;
            }

            return _history.Pop();
        }

        public void ClearHistory()
        {
            _history.Clear();
        }
    }
}