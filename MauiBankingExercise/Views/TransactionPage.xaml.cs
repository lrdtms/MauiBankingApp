using MauiBankingExercise.Services;
using MauiBankingExercise.ViewModel;

namespace MauiBankingExercise.Views;

public partial class TransactionPage : ContentPage
{
	public TransactionPage(DataBaseService databaseService, int customerId)
	{
		InitializeComponent();
        // Inject database service and customerId into the ViewModel
        BindingContext = new TransactionViewModel(databaseService, customerId);
    }
}