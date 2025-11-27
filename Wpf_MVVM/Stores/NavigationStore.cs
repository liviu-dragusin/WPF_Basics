using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wpf_MVVM.ViewModels;

namespace Wpf_MVVM.Stores
{
    public class NavigationStore
    {

        public ViewModelBase _currentViewModels;
        public event Action CurentViewModelChanged;
        public ViewModelBase CurrentViewModels
        {
            get => _currentViewModels;
            set
            {
                _currentViewModels = value;
                OnCurentViewModelChanged();
            }
        }

        private void OnCurentViewModelChanged()
        {
            CurentViewModelChanged?.Invoke();
        }

    }
}
