using MauiBankingExercise.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MauiBankingExercise.Services
{
    public class DataBaseService
    {
        private readonly SQLiteConnection _db;
        public SQLiteConnection Connection => _db;

        public DataBaseService(SQLiteConnection connection)
        {
            _db = connection; // injected connection
        }

        public List<(string FirstName, string LastName)> GetCustomerNames()
        {
            return _db.Table<Customer>().Select(c => (c.FirstName, c.LastName)).ToList();
        }

        public List<Account> GetAccountsByCustomerId(int customerId)
        {
            return _db.Table<Account>().Where(a => a.CustomerId == customerId).ToList();
        }

        public List<Transaction> GetTransactionsByCustomerId(int customerId)
        {
            var accounts = _db.Table<Account>().Where(a => a.CustomerId == customerId).ToList();
            if (!accounts.Any()) return new List<Transaction>();

            var accountIds = accounts.Select(a => a.AccountId).ToList();
            return _db.Table<Transaction>().Where(t => accountIds.Contains(t.AccountId)).ToList();
        }

        public Transaction AddTransaction(int accountId, int transactionTypeId, decimal amount, string description)
        {
            var account = _db.Table<Account>().FirstOrDefault(a => a.AccountId == accountId);
            if (account == null) throw new Exception("Account not found");

            if (transactionTypeId == 1) account.AccountBalance += amount;
            else if (transactionTypeId == 2)
            {
                if (account.AccountBalance < amount) throw new Exception("Insufficient funds");
                account.AccountBalance -= amount;
            }
            else throw new Exception("Invalid transaction type");

            _db.Update(account);

            var transaction = new Transaction
            {
                AccountId = accountId,
                TransactionTypeId = transactionTypeId,
                Amount = amount,
                Description = description,
                TransactionDate = DateTime.Now
            };

            _db.Insert(transaction);
            return transaction;
        }

        public List<Transaction> GetTransactionsByAccountId(int accountId)
        {
            return _db.Table<Transaction>()
                      .Where(t => t.AccountId == accountId)
                      .OrderByDescending(t => t.TransactionDate)
                      .ToList();
        }

    }
}
