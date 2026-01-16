using System;
using GymManagement.ViewModels;

namespace GymManagement.Services
{
    /// <summary>
    /// Interface for navigation service to switch between views.
    /// </summary>
    public interface INavigationService
    {
        BaseViewModel? CurrentView { get; }
        event Action? CurrentViewChanged;

        void NavigateTo<TViewModel>() where TViewModel : BaseViewModel;
        void NavigateTo(BaseViewModel viewModel);
    }
}
