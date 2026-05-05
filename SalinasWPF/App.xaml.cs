using System.Windows;
using Microsoft.Extensions.Configuration;
using SalinasFramework;
using SalinasFramework.Commands;
using SalinasFramework.Queries;
using SalinasWPF.Services;
using SalinasWPF.Stores;
using SalinasWPF.ViewModels;
using SalinasWPF.Views;

namespace SalinasWPF
{
    public partial class App : Application
    {
        private NavigationStore _navigationStore = null!;
        private Repository _repository = null!;
        private CreateCommand _createCommand = null!;
        private UpdateCommand _updateCommand = null!;
        private DeleteCommand _deleteCommand = null!;
        private GetAllCarwash _getAllCarwash = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Build configuration from appsettings.json
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Repository and commands
            _repository     = new Repository(configuration);
            _createCommand  = new CreateCommand(_repository);
            _updateCommand  = new UpdateCommand(_repository);
            _deleteCommand  = new DeleteCommand(_repository);
            _getAllCarwash   = new GetAllCarwash(_repository);

            // Navigation store
            _navigationStore = new NavigationStore();

            // Start on the Home view
            _navigationStore.CurrentViewModel = CreateHomeViewModel();

            // Open main window
            var mainWindow = new MainView
            {
                DataContext = new MainViewModel(_navigationStore)
            };
            mainWindow.Show();
        }

        private HomeViewModel CreateHomeViewModel()
        {
            return new HomeViewModel(
                new NavigationService<AddCarwashViewModel>(_navigationStore, CreateAddCarwashViewModel)
            );
        }

        private AddCarwashViewModel CreateAddCarwashViewModel()
        {
            return new AddCarwashViewModel(
                _createCommand,
                _getAllCarwash,
                _updateCommand,
                _deleteCommand,
                new NavigationService<HomeViewModel>(_navigationStore, CreateHomeViewModel)
            );
        }
    }
}
