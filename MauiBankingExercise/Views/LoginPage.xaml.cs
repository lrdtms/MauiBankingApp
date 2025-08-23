namespace MauiBankingExercise.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}
    private async void OnNextPageClicked(object sender, EventArgs e)
    {
        // Replace NextPage with your actual page
        await Shell.Current.GoToAsync(nameof(CustomerSelectionPage));
    }
}