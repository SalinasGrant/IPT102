using System;
using SalinasWPF.Services;

namespace SalinasWPF.Commands
{
    public class OpenHomeCommand : BaseCommand
    {
        private readonly INavigationService _navigationService;

        public OpenHomeCommand(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public override void Execute(object? parameter)
        {
            _navigationService.Navigate();
        }
    }
}
