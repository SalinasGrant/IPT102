using System;
using SalinasWPF.ViewModels;

namespace SalinasWPF.Commands
{
    public class AddCarwash : BaseCommand
    {
        private readonly AddCarwashViewModel _viewModel;

        public AddCarwash(AddCarwashViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _viewModel.SaveCarwash();
        }
    }
}
