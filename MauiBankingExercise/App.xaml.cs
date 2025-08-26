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
            try
            {
                // Define DB path
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "banking.db");
                Console.WriteLine($"Database Path: {dbPath}");

                // Create synchronous SQLite connection
                var connection = new SQLiteConnection(dbPath, SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite);
                Console.WriteLine("Database connection created");

                // Inject connection into service
                var dbService = new DataBaseService(connection);
                BankingSeeder.Seed(connection);
                Console.WriteLine("Database seeded successfully");

                MainPage = new AppShell();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing database: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw; // Rethrow to let the application crash report handle it
            }

            // Register routes for navigation
            Routing.RegisterRoute(nameof(CustomerSelectionPage), typeof(CustomerSelectionPage));
            Routing.RegisterRoute(nameof(CustomerDashboardPage), typeof(CustomerDashboardPage));
            Routing.RegisterRoute(nameof(TransactionPage), typeof(TransactionPage));
        }
    }
}
