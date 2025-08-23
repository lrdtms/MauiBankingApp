using MauiBankingExercise.Services;
using System.Collections.ObjectModel;

namespace MauiBankingExercise.ViewModel
{
    public class CustomerSelectionViewModel
    {
        private readonly DataBaseService _databaseService;
        public ObservableCollection<string> Customers { get; set; }

        public CustomerSelectionViewModel(DataBaseService databaseService)
        {
            _databaseService = databaseService;
            Customers = new ObservableCollection<string>();

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            var customerList = _databaseService.GetCustomerNames();
            foreach (var (firstName, lastName) in customerList)
            {
                Customers.Add($"{firstName} {lastName}");
            }
        }
    }
}
