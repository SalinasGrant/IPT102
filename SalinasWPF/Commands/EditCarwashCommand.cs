using System;
using Domain.Models;
using SalinasWPF.ViewModels;

namespace SalinasWPF.Commands
{
    public class EditCarwashCommand : BaseCommand
    {
        private readonly AddCarwashViewModel _viewModel;

        public EditCarwashCommand(AddCarwashViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is Carwash carwash)
            {
                _viewModel.LoadCarwashForEdit(carwash);
            }
        }
    }
}
