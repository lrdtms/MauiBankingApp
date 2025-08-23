namespace MauiBankingExercise.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}
    private async void OnNextPageClicked(object sender, EventArgs e)
    {
        // Navigate to CustomerSelectionPage via Shell
        await Shell.Current.GoToAsync(nameof(CustomerSelectionPage));
    }
}