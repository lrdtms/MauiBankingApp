using MauiBankingExercise.Services;
using MauiBankingExercise.ViewModel;

namespace MauiBankingExercise.Views;

public partial class CustomerDashboardPage : ContentPage
{
	public CustomerDashboardPage(DataBaseService databaseService, int customerId)
	{
		InitializeComponent();
        // Inject database service and customerId into the ViewModel
        BindingContext = new CustomerDashboardViewModel(databaseService, customerId);
    }
}