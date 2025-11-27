using System;
using Wpf_MVVM.Services;
using Wpf_MVVM.ViewModels;

namespace Wpf_MVVM.Commands
{
    public class NavigateCommand : CommandBase
    {
        private readonly NavigationService _navigationService;
        private readonly Type _viewModelType;

        public NavigateCommand(NavigationService navigationService, Type viewModelType)
        {
            _navigationService = navigationService;
            _viewModelType = viewModelType;
        }

        public override void Execute(object? parameter)
        {
            _navigationService.Navigate(_viewModelType);
        }
    }
}