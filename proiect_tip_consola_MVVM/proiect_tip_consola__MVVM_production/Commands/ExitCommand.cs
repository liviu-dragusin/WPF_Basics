using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace proiect_tip_consola__MVVM_production.Commands
{
    public class ExitCommand : CommandBase
    {

        // Constructor
        public override void Execute(object? parameter)
        {
            Application.Current.Shutdown();
        }
    }
}
