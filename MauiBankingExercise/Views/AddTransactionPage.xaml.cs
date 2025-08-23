using MauiBankingExercise.Models;
using MauiBankingExercise.Services;
using Microsoft.Maui.Controls;

namespace MauiBankingExercise.Views;

[QueryProperty(nameof(AccountId), "AccountId")]
public partial class AddTransactionPage : ContentPage
{
    private readonly DataBaseService _databaseService;

    public int AccountId { get; set; }

    public AddTransactionPage(DataBaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        if (!decimal.TryParse(amountEntry.Text, out decimal amount))
        {
            await DisplayAlert("Error", "Invalid amount", "OK");
            return;
        }

        if (transactionTypePicker.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Select transaction type", "OK");
            return;
        }

        int transactionTypeId = transactionTypePicker.SelectedIndex == 0 ? 1 : 2; // Deposit=1, Withdrawal=2
        string description = descriptionEntry.Text;

        try
        {
            var transaction = _databaseService.AddTransaction(AccountId, transactionTypeId, amount, description);

            await DisplayAlert("Success", "Transaction added!", "OK");

            // Optionally, navigate back
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
