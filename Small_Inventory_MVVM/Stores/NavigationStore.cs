using Small_Inventory_MVVM.ViewModels;
using System;

namespace Small_Inventory_MVVM.Stores
{
    public class NavigationStore
    {
        private ViewModelBase? _currentViewModel;

        public event Action? CurrentViewModelChanged;

        public ViewModelBase? CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                CurrentViewModelChanged?.Invoke();
            }
        }
    }
}