using Core.Interfaces;
using Core.UseCases;
using Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StockMarketForm
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var assembly = typeof(Program).Assembly;
            using var stream = assembly.GetManifestResourceStream("StockMarketForm.Endpoints.json");
            using var reader = new StreamReader(stream);
            string jsonText = reader.ReadToEnd();

            var jsonConfig = new ConfigurationBuilder()
                .AddJsonStream(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(jsonText)))
                .Build();

            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(jsonConfig);
            services.AddScoped<IStockMarketUseCase, StockMarketUseCase>();
            services.AddScoped<IGetStockPricesUseCase, GetStockPriceUseCase>();
            services.AddScoped<IGetStockKPIUseCase, GetStockKPIUseCase>();
            services.AddScoped<IGetStockReportUseCase, GetStockReportUseCase>();
            services.AddScoped<IFileConversionUseCase, FileConversionUseCase>();
            services.AddScoped<IHttpRequestSender, HttpRequestSender>();
            services.AddSingleton<IGetShortsUseCase, GetShortsUseCase>();
            services.AddSingleton<IGetInsidersUseCase, GetInsidersUseCase>();
            services.AddSingleton<IGetMetadataUseCase, GetMetadataUseCase>();
            services.AddScoped<IGetCalendarUseCase, GetCalendarUseCase>();

            var serviceProvider = services.BuildServiceProvider();

            ApplicationConfiguration.Initialize();
            Application.Run(new StockMarketForm(
                serviceProvider.GetRequiredService<IStockMarketUseCase>(),
                serviceProvider.GetRequiredService<IGetStockPricesUseCase>(),
                serviceProvider.GetRequiredService<IGetStockKPIUseCase>(),
                serviceProvider.GetRequiredService<IGetStockReportUseCase>(),
                serviceProvider.GetRequiredService<IFileConversionUseCase>(),
                serviceProvider.GetRequiredService<IGetShortsUseCase>(),
                serviceProvider.GetRequiredService<IGetInsidersUseCase>(),
                serviceProvider.GetRequiredService<IGetMetadataUseCase>(),
                serviceProvider.GetRequiredService<IGetCalendarUseCase>()
            ));
        }
    }
}
