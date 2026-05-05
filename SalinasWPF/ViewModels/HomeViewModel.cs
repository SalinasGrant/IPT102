using System.Windows.Input;
using SalinasWPF.Commands;
using SalinasWPF.Services;

namespace SalinasWPF.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        public ICommand NavigateAddCarwashCommand { get; }

        public HomeViewModel(INavigationService addCarwashNavigationService)
        {
            NavigateAddCarwashCommand = new OpenAddCarwashCommand(addCarwashNavigationService);
        }
    }
}
