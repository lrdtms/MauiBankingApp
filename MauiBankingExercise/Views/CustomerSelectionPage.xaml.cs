using MauiBankingExercise.Models;
using MauiBankingExercise.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace MauiBankingExercise.Views
{
    public partial class CustomerSelectionPage : ContentPage
    {
        private readonly CustomerSelectionViewModel _viewModel;

        public CustomerSelectionPage(CustomerSelectionViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
        }

        private async void OnCustomerSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Customer selectedCustomer)
            {
                await Shell.Current.GoToAsync($"{nameof(CustomerDashboardPage)}?CustomerId={selectedCustomer.CustomerId}");
            }
        }

    }
}
