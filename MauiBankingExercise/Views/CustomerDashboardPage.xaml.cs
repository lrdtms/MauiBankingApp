using MauiBankingExercise.Models;
using MauiBankingExercise.Services;
using MauiBankingExercise.ViewModel;
using Microsoft.Maui.Controls;

namespace MauiBankingExercise.Views
{
    [QueryProperty(nameof(CustomerId), "CustomerId")]
    public partial class CustomerDashboardPage : ContentPage
    {
        private readonly DataBaseService _databaseService;

        private int _customerId;
        public int CustomerId
        {
            get => _customerId;
            set
            {
                _customerId = value;
                // Only set BindingContext after CustomerId is populated
                BindingContext = new CustomerDashboardViewModel(_databaseService, _customerId);
            }
        }

        public CustomerDashboardPage(DataBaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }

        // Keep OnAppearing if needed for other logic
        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        private async void OnAccountSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Account selectedAccount)
            {
                await Shell.Current.GoToAsync($"{nameof(TransactionPage)}?AccountId={selectedAccount.AccountId}");
            }
        }
    }
}
