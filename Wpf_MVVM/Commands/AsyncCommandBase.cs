using System;
using System.Threading.Tasks;

namespace Wpf_MVVM.Commands
{
    public abstract class AsyncCommandBase : CommandBase
    {
        private bool _isExecuting;
        public bool IsExecuting
        {
            get { return _isExecuting; }
            set
            {
                _isExecuting = value;
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter) // Modificat: object?
        {
            return !IsExecuting && base.CanExecute(parameter);
        }

        public override async void Execute(object? parameter) // Modificat: object?
        {
            IsExecuting = true;

            try
            {
                await ExecuteAsync(parameter);
            }
            finally
            {
                IsExecuting = false;
            }
        }

        public abstract Task ExecuteAsync(object? parameter); // Modificat: object?
    }
}