using MauiBankingExercise.Services;
using MauiBankingExercise.ViewModel;

namespace MauiBankingExercise.Views
{
    [QueryProperty(nameof(AccountId), "AccountId")]
    public partial class TransactionPage : ContentPage
    {
        private readonly DataBaseService _databaseService;

        public int AccountId { get; set; }

        public TransactionPage(DataBaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            BindingContext = new TransactionViewModel(_databaseService, AccountId);
        }

        private async void OnAddTransactionClicked(object sender, EventArgs e)
        {
            // Resolve the page via DI
            var page = App.Services.GetService<AddTransactionPage>();

            if (page == null)
                return;

            // Set the AccountId for the new page
            page.AccountId = AccountId;

            // Navigate to the AddTransactionPage
            await Navigation.PushAsync(page);
        }


    }
}
