using MauiBankingExercise.Services;
using SQLite;
using System.IO;

namespace MauiBankingExercise
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Define DB path
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "MauiBankDatabase.db3");

            // Create synchronous SQLite connection
            var sqliteConnection = new SQLiteConnection(dbPath);

            // Seed database (creates tables + inserts data)
            BankingSeeder.Seed(sqliteConnection);

            // Inject connection into service
            var dbService = new DataBaseService(sqliteConnection);

            MainPage = new AppShell();
        }
    }
}
