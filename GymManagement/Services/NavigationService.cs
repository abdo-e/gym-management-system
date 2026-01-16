using System;
using GymManagement.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace GymManagement.Services
{
    /// <summary>
    /// Service for navigating between different views in the application.
    /// </summary>
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private BaseViewModel? _currentView;

        public event Action? CurrentViewChanged;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public BaseViewModel? CurrentView
        {
            get => _currentView;
            private set
            {
                if (_currentView != value)
                {
                    _currentView = value;
                    CurrentViewChanged?.Invoke();
                }
            }
        }

        /// <summary>
        /// Navigates to the specified view model type.
        /// The view model is resolved from the DI container.
        /// </summary>
        public void NavigateTo<TViewModel>() where TViewModel : BaseViewModel
        {
            var viewModel = _serviceProvider.GetRequiredService<TViewModel>();
            CurrentView = viewModel;
        }

        /// <summary>
        /// Navigates to the specified view model instance.
        /// </summary>
        public void NavigateTo(BaseViewModel viewModel)
        {
            CurrentView = viewModel;
        }
    }
}
