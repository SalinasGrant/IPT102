using System;
using SalinasWPF.Services;

namespace SalinasWPF.Commands
{
    public class OpenAddCarwashCommand : BaseCommand
    {
        private readonly INavigationService _navigationService;

        public OpenAddCarwashCommand(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public override void Execute(object? parameter)
        {
            _navigationService.Navigate();
        }
    }
}
