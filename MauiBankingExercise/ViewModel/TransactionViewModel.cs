using MauiBankingExercise.Models;
using MauiBankingExercise.Services;
using System.Collections.ObjectModel;

namespace MauiBankingExercise.ViewModel
{
    public class TransactionViewModel
    {
        private readonly DataBaseService _databaseService;
        private readonly int _customerId;
        public ObservableCollection<Transaction> Transactions { get; set; }

        public TransactionViewModel(DataBaseService databaseService, int customerId)
        {
            _databaseService = databaseService;
            _customerId = customerId;
            Transactions = new ObservableCollection<Transaction>();

            LoadTransactions();
        }

        private void LoadTransactions()
        {
            var transactionList = _databaseService.GetTransactionsByCustomerId(_customerId);
            foreach (var t in transactionList)
            {
                Transactions.Add(t);
            }
        }
    }
}
