using System;
using Wpf_MVVM.Stores;
using Wpf_MVVM.ViewModels;

namespace Wpf_MVVM.Services
{
    public class NavigationService
    {
        private readonly NavigationStore _navigationStore;
        // Folosiți un singur nume de câmp pentru fabrică (factory)
        private readonly Func<Type, ViewModelBase> _viewModelFactory;

        // Păstrați un singur constructor pe care îl va folosi Dependency Injection
        public NavigationService(NavigationStore navigationStore, Func<Type, ViewModelBase> viewModelFactory)
        {
            _navigationStore = navigationStore;
            _viewModelFactory = viewModelFactory;
        }

        // Metoda Navigate trebuie să utilizeze fabrica pentru a crea ViewModel-ul
        public void Navigate(Type viewModelType)
        {
            // Asigurați-vă că fabrica nu este null înainte de a o apela
            if (_viewModelFactory != null)
            {
                ViewModelBase viewModel = _viewModelFactory(viewModelType);
                _navigationStore.CurrentViewModels = viewModel;
            }
        }
    }
}