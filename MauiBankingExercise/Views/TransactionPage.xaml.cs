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
    }
}
