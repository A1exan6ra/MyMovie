using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyMovie.DataAccess.Database;
using MyMovie.Services.DependencyInjection;
using MyMovie.UI.Forms;

namespace MyMovie.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();
            ConfigureServices(services);

            var serviceProvider = services.BuildServiceProvider();

            // Применяем миграции и сиды
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<MyMovieDbContext>();
                context.Database.Migrate();
                context.SeedAsync().Wait();
            }

            Application.Run(serviceProvider.GetRequiredService<MainForm>());
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Конфигурация
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            services.AddSingleton<IConfiguration>(configuration);

            // DbContext
            services.AddDbContext<MyMovieDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("PostgreSQLConnection")));

            // Наши сервисы
            services.AddMyMovieServices();

            // Формы
            services.AddScoped<MainForm>();
            services.AddScoped<LoginForm>();
            services.AddScoped<RegisterForm>();
            services.AddScoped<SettingsForm>();
            services.AddScoped<HistoryForm>();
            services.AddScoped<PlaylistForm>();
            services.AddScoped<MovieDetailsForm>();
            services.AddScoped<VideoPlayerForm>();
        }
    }
}