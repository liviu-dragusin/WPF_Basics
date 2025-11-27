using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace proiect_tip_consola__MVVM_production.ViewModels
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // For the properties in the ViewModel to notify the View when their values change
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
