using MauiBankingExercise.Models;
using MauiBankingExercise.Services;
using System.Collections.ObjectModel;

namespace MauiBankingExercise.ViewModel
{
    public class TransactionViewModel
    {
        private readonly DataBaseService _databaseService;
        private readonly int _accountId;

        public ObservableCollection<Transaction> Transactions { get; set; }

        public TransactionViewModel(DataBaseService databaseService, int accountId)
        {
            _databaseService = databaseService;
            _accountId = accountId;
            Transactions = new ObservableCollection<Transaction>();

            LoadTransactions();
        }

        private void LoadTransactions()
        {
            var transactionList = _databaseService.GetTransactionsByAccountId(_accountId);
            Transactions.Clear();
            foreach (var t in transactionList)
            {
                Transactions.Add(t);
            }
        }

        // Optional: dynamically add new transactions
        public void AddTransaction(Transaction transaction)
        {
            _databaseService.AddTransaction(
                transaction.AccountId,
                transaction.TransactionTypeId,
                transaction.Amount,
                transaction.Description);

            Transactions.Add(transaction); // Updates UI automatically
        }
    }
}
