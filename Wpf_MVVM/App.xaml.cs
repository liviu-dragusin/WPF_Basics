using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Windows;
using Wpf_MVVM.DbContexts;
using Wpf_MVVM.Models;
using Wpf_MVVM.Services;
using Wpf_MVVM.Services.ReservationConflictValidators;
using Wpf_MVVM.Services.ReservationCreators;
using Wpf_MVVM.Services.ReservationProviders;
using Wpf_MVVM.Stores;
using Wpf_MVVM.ViewModels;

namespace Wpf_MVVM
{
    public partial class App : Application
    {
        private const string CONNECTION_STRING = "Data Source=reservoom.db";
        private readonly IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder().ConfigureServices(services =>
            {
                // DbContext Factory
                services.AddSingleton(new ReservoomDbContextFactory(CONNECTION_STRING));

                // Services
                services.AddSingleton<IReservationProvider, DatabaseReservationProvider>();
                services.AddSingleton<IReservationCreator, DatabaseReservationCreator>();
                services.AddSingleton<IReservationConflictValidators, DatabaseReservationConflictValidator>();

                services.AddTransient<ReservationBook>();
                services.AddSingleton<Hotel>((s) => new Hotel("SingletonSean Suites", s.GetRequiredService<ReservationBook>()));

                // Stores (Singletons)
                services.AddSingleton<HotelStore>();
                services.AddSingleton<NavigationStore>();

                // Navigation Service (folosind o fabrică de ViewModel)
                services.AddSingleton<Func<Type, ViewModelBase>>(serviceProvider => (viewModelType) =>
                {
                    return (ViewModelBase)serviceProvider.GetRequiredService(viewModelType);
                });

                services.AddSingleton<NavigationService>();

                // ViewModels (Transient - o nouă instanță de fiecare dată când este cerută)
                services.AddTransient<ReservationListingViewModel>((s) => CreateReservationListingModel(s));
                services.AddTransient<MakeReservationViewModel>();

                // Main ViewModel (Singleton)
                services.AddSingleton<MainViewModel>();

                // Main Window (Singleton)
                services.AddSingleton<MainWindow>(s => new MainWindow()
                {
                    DataContext = s.GetRequiredService<MainViewModel>()
                });
            }).Build();
        }

        private ReservationListingViewModel CreateReservationListingModel(IServiceProvider services)
        {
            return ReservationListingViewModel.LoadViewModel(
                services.GetRequiredService<HotelStore>(),
                services.GetRequiredService<NavigationService>());
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            // Rulează migrațiile bazei de date
            ReservoomDbContextFactory reservoomDbContextFactory = _host.Services.GetRequiredService<ReservoomDbContextFactory>();
            using (ReservoomDbContext dbContext = reservoomDbContextFactory.CreateDbContext())
            {
                await dbContext.Database.MigrateAsync();
            }

            // Setează vizualizarea inițială
            NavigationService navigationService = _host.Services.GetRequiredService<NavigationService>();
            navigationService.Navigate(typeof(ReservationListingViewModel));

            MainWindow = _host.Services.GetRequiredService<MainWindow>();
            MainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();

            base.OnExit(e);
        }
    }
}