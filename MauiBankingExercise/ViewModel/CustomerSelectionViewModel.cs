using MauiBankingExercise.Models;
using MauiBankingExercise.Services;
using System.Collections.ObjectModel;

namespace MauiBankingExercise.ViewModel
{
    public class CustomerSelectionViewModel
    {
        private readonly DataBaseService _databaseService;
        public ObservableCollection<Customer> Customers { get; set; }

        public CustomerSelectionViewModel(DataBaseService databaseService)
        {
            _databaseService = databaseService;
            Customers = new ObservableCollection<Customer>();

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            var customerList = _databaseService.Connection.Table<Customer>().ToList();
            foreach (var customer in customerList)
            {
                Customers.Add(customer);
            }
        }
    }
}
