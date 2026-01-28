using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using GymManagement.Data;
using GymManagement.Services;
using GymManagement.ViewModels;

namespace GymManagement
{
    /// <summary>
    /// Application entry point with dependency injection configuration.
    /// </summary>
    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider;

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Database context
            services.AddDbContext<GymDbContext>(options =>
                options.UseSqlite("Data Source=GymManagement.db"));

            // Services
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IMemberService, MemberService>();
            services.AddScoped<IMembershipPlanService, MembershipPlanService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IMeasurementService, MeasurementService>();

            // ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<MembersViewModel>();
            services.AddTransient<MembershipPlansViewModel>();
            services.AddTransient<PaymentsViewModel>();
            services.AddTransient<AttendanceViewModel>();
            services.AddTransient<AdminsViewModel>();
            services.AddTransient<ProgressTrackingViewModel>();

            // Main Window
            services.AddSingleton<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Initialize database
            using (var scope = _serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<GymDbContext>();
                context.Database.EnsureCreated();
                DbInitializer.Initialize(context);
            }

            // Show main window
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.DataContext = _serviceProvider.GetRequiredService<MainViewModel>();
            
            // Set up login view model
            var loginViewModel = _serviceProvider.GetRequiredService<LoginViewModel>();
            mainWindow.SetLoginViewModel(loginViewModel);
            
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider.Dispose();
            base.OnExit(e);
        }
    }
}
