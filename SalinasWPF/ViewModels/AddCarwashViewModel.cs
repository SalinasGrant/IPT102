using SalinasWPF.ViewModels;
using Domain.Commands;
using Domain.Models;
using Domain.Queries;
using SalinasWPF.Commands;
using SalinasWPF.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SalinasWPF.ViewModels
{
    public class AddCarwashViewModel : BaseViewModel
    {
        private readonly ICreateCommand _createCarwash;
        private readonly IGetallCarwash _getAllCarwash;
        private readonly IUpdateCommand _updateCarwash;
        private readonly IDeleteCommand _deleteCarwash;

        private string _customersname = string.Empty;
        private string _contactnumber = string.Empty;
        private string _carmodel = string.Empty;
        private string _carcolor = string.Empty;
        private string _searchText = string.Empty;
        private bool _isEditMode = false;
        private int _currentCarID;
        private readonly ObservableCollection<Carwash> _allCarwash = new();

        public AddCarwashViewModel(
            ICreateCommand createCarwash,
            IGetallCarwash getAllCarwash,
            IUpdateCommand updateCarwash,
            IDeleteCommand deleteCarwash,
            INavigationService homeNavigationService)
        {
            _createCarwash = createCarwash;
            _getAllCarwash = getAllCarwash;
            _updateCarwash = updateCarwash;
            _deleteCarwash = deleteCarwash;

            CarwashList = new ObservableCollection<Carwash>();

            SaveCommand = new AddCarwash(this);
            UpdateCommand = new UpdateCarwashCommand(this);
            DeleteCommand = new DeleteCarwashCommand(this);
            EditCommand = new EditCarwashCommand(this);
            CancelCommand = new OpenHomeCommand(homeNavigationService);

            _ = LoadCarwashAsync();
        }

        public ObservableCollection<Carwash> CarwashList { get; }

        public string Customersname
        {
            get => _customersname;
            set { _customersname = value; OnPropertyChanged(nameof(Customersname)); }
        }

        public string Contactnumber
        {
            get => _contactnumber;
            set { _contactnumber = value; OnPropertyChanged(nameof(Contactnumber)); }
        }

        public string Carmodel
        {
            get => _carmodel;
            set { _carmodel = value; OnPropertyChanged(nameof(Carmodel)); }
        }

        public string Carcolor
        {
            get => _carcolor;
            set { _carcolor = value; OnPropertyChanged(nameof(Carcolor)); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); FilterCarwash(); }
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                _isEditMode = value;
                OnPropertyChanged(nameof(IsEditMode));
                OnPropertyChanged(nameof(IsAddMode));
                OnPropertyChanged(nameof(SaveButtonText));
            }
        }

        public bool IsAddMode => !IsEditMode;
        public string SaveButtonText => IsEditMode ? "Update" : "Save";

        public ICommand SaveCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand CancelCommand { get; }

        public async void SaveCarwash()
        {
            if (IsEditMode) { await UpdateCarwash(); return; }

            if (string.IsNullOrWhiteSpace(Customersname))
            {
                System.Windows.MessageBox.Show("Carwash Name is required.", "Validation",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                var Carwash = new Carwash
                {
                    Customersname = Customersname,
                    Contactnumber = Contactnumber,
                    Carmodel = Carmodel,
                    Carcolor = Carcolor
                };

                await _createCarwash.ExecuteAsync(Carwash);
                ClearForm();
                await LoadCarwashAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error saving: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public async Task UpdateCarwash()
        {
            if (string.IsNullOrWhiteSpace(Customersname))
            {
                System.Windows.MessageBox.Show("Carwash Name is required.", "Validation",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                var Carwash = new Carwash
                {
                    CarID = _currentCarID,
                    Customersname = Customersname,
                    Contactnumber = Contactnumber,
                    Carmodel = Carmodel,
                    Carcolor = Carcolor
                };

                await _updateCarwash.ExecuteAsync(Carwash);
                ClearForm();
                IsEditMode = false;
                await LoadCarwashAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public async void DeleteCarwash(Carwash Carwash)
        {
            var result = System.Windows.MessageBox.Show(
                $"Are you sure you want to delete \"{Carwash.Customersname}\"?",
                "Confirm Delete",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result != System.Windows.MessageBoxResult.Yes) return;

            try
            {
                await _deleteCarwash.ExecuteAsync(Carwash);
                await LoadCarwashAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public void LoadCarwashForEdit(Carwash Carwash)
        {
            _currentCarID = Carwash.CarID;
            Customersname = Carwash.Customersname;
            Contactnumber = Carwash.Contactnumber;
            Carmodel = Carwash.Carmodel;
            Carcolor = Carwash.Carcolor;
            IsEditMode = true;
        }

        private void ClearForm()
        {
            Customersname = string.Empty;
            Contactnumber = string.Empty;
            Carmodel = string.Empty;
            Carcolor = string.Empty;
            IsEditMode = false;
            _currentCarID = 0;
        }

        private async Task LoadCarwashAsync()
        {
            var result = await _getAllCarwash.ExecuteAsync();

            _allCarwash.Clear();
            CarwashList.Clear();

            if (result != null)
            {
                foreach (var s in result)
                {
                    _allCarwash.Add(s);
                    CarwashList.Add(s);
                }
            }
        }

        private void FilterCarwash()
        {
            CarwashList.Clear();

            var source = string.IsNullOrWhiteSpace(SearchText)
                ? _allCarwash
                : _allCarwash.Where(s =>
                    s.Customersname.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    s.Contactnumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    s.Carmodel.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    s.Carcolor.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            foreach (var s in source)
                CarwashList.Add(s);
        }
    }
}