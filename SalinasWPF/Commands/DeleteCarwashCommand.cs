using System;
using Domain.Models;
using SalinasWPF.ViewModels;

namespace SalinasWPF.Commands
{
    public class DeleteCarwashCommand : BaseCommand
    {
        private readonly AddCarwashViewModel _viewModel;

        public DeleteCarwashCommand(AddCarwashViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is Carwash carwash)
            {
                _viewModel.DeleteCarwash(carwash);
            }
        }
    }
}
