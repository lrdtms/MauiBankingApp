using MauiBankingExercise.Models;
using MauiBankingExercise.Services;
using System.Collections.ObjectModel;

namespace MauiBankingExercise.ViewModel
{
    public class CustomerDashboardViewModel
    {
        private readonly DataBaseService _databaseService;
        private readonly int _customerId;

        public ObservableCollection<Account> Accounts { get; set; }

        public CustomerDashboardViewModel(DataBaseService databaseService, int customerId)
        {
            _databaseService = databaseService;
            _customerId = customerId;
            Accounts = new ObservableCollection<Account>();

            LoadAccounts();
        }

        private void LoadAccounts()
        {
            var accountList = _databaseService.GetAccountsByCustomerId(_customerId);
            foreach (var account in accountList)
            {
                Accounts.Add(account);
            }
        }
    }
}
