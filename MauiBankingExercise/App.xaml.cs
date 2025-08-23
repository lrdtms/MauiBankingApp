using MauiBankingExercise.Services;
using MauiBankingExercise.Views;
using SQLite;
using System.IO;

namespace MauiBankingExercise
{
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; }
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            Services = serviceProvider;
            // Define DB path
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "MauiBankDatabase.db3");

            // Create synchronous SQLite connection
            var sqliteConnection = new SQLiteConnection(dbPath);

            // Seed database (creates tables + inserts data)
            //BankingSeeder.Seed(sqliteConnection);

            // Inject connection into service
            var dbService = new DataBaseService(sqliteConnection);

            MainPage = new AppShell();

            // Register routes for navigation
            Routing.RegisterRoute(nameof(CustomerSelectionPage), typeof(CustomerSelectionPage));
            Routing.RegisterRoute(nameof(CustomerDashboardPage), typeof(CustomerDashboardPage));
            Routing.RegisterRoute(nameof(TransactionPage), typeof(TransactionPage));
        }
    }
}
