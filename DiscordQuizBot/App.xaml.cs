using Discord;
using DiscordQuizBot.Helpers;
using DiscordQuizBot.QuizConnections;
using DiscordQuizBot.Repositories;
using DiscordQuizBot.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Configuration;
using System.Data;
using System.Windows;
using static DiscordQuizBot.Helpers.APIHelper;

namespace DiscordQuizBot
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        private readonly IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                    .ConfigureAppConfiguration((context, config) =>
                    {
                        // Load appsettings.json
                        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                    })
                    .UseSerilog((context, services, loggerConfiguration) =>
                    {
                        // 2. Configure Serilog from the IConfiguration object (appsettings.json)
                        loggerConfiguration
                        .ReadFrom.Configuration(context.Configuration)
                        .ReadFrom.Services(services)
                        .Enrich.FromLogContext();
                    })
                    .ConfigureServices(ConfigureServices) // 3. Configure your app components
                    .Build();
        }

        private static void ConfigureServices(HostBuilderContext context, IServiceCollection services)
        {
            // --- 1. Register your Services ---
            // services.AddSingleton<IDataService, DataService>();
            services.AddTransient<MainWindow>();
            services.AddSingleton<IDiscordService, DiscordService>();
            services.AddSingleton<ISQLHelper, SQLHelper>();
            services.AddSingleton<IUserRepo, UserRepo>();
            services.AddSingleton<IQuizTypeRepo, QuizTypeRepo>();
            services.AddSingleton<IQuizTypeService, QuizTypeService>();
            services.AddSingleton<IQuizService, QuizService>();
            services.AddSingleton<IQuizFactory, QuizFactory>();
            services.AddSingleton<IQuestionService, QuestionService>();
            services.AddSingleton<IDataCache, DataCache>();
          
            services.AddSingleton<ITextService,TextService>();
            services.AddTransient<IApiHelper,ApiHelper>();

            //Quiz Connectors
            services.AddTransient<MTGQuizConnection>();
            services.AddTransient<CountriesConnection>();
            services.AddTransient<PokemonQuizConnection>();
            services.AddTransient<GenshinConnection>();



        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            // Start the host (runs background services, etc., if any)
            await _host.StartAsync();

            // Resolve the logger and the main window
            var logger = _host.Services.GetRequiredService<ILogger<App>>();
            Log.Information("Application Starting");

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            // Log shutdown and stop the host

            Log.Information("Application shutting down.");

            using (_host)
            {
                await _host.StopAsync();
            }

            base.OnExit(e);
        }
    }

}
