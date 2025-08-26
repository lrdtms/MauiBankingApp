using MauiBankingExercise.Services;
using MauiBankingExercise.ViewModel;
using MauiBankingExercise.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SQLite;
using System.IO;

namespace MauiBankingExercise
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Use the same DB path as App.xaml.cs
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "banking.db");
            var sqliteConnection = new SQLiteConnection(dbPath);

            // Optionally seed database here (uncomment if you want to seed only once)
            //BankingSeeder.Seed(sqliteConnection);

            // Register singleton using the connection
            builder.Services.AddSingleton<DataBaseService>(s => new DataBaseService(sqliteConnection));

            // Register ViewModels and Pages
            builder.Services.AddTransient<CustomerSelectionViewModel>();
            builder.Services.AddTransient<CustomerDashboardViewModel>();
            builder.Services.AddTransient<TransactionViewModel>();
            builder.Services.AddTransient<CustomerSelectionPage>();
            builder.Services.AddTransient<CustomerDashboardPage>();
            builder.Services.AddTransient<TransactionPage>();
            builder.Services.AddTransient<AddTransactionPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
