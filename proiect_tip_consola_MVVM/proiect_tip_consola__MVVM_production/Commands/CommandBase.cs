using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace proiect_tip_consola__MVVM_production.Commands
{
    public abstract class CommandBase : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        // By default, commands are always executable
        public virtual bool CanExecute(object? parameter)
        {
            return true;
        }

        // Abstract method to be implemented by derived classes
        public abstract void Execute(object? parameter);

        protected void OnCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, new EventArgs());
        }
    }
}
