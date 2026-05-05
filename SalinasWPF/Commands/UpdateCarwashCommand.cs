using System;
using SalinasWPF.ViewModels;

namespace SalinasWPF.Commands
{
    public class UpdateCarwashCommand : BaseCommand
    {
        private readonly AddCarwashViewModel _viewModel;

        public UpdateCarwashCommand(AddCarwashViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _ = _viewModel.UpdateCarwash();
        }
    }
}
