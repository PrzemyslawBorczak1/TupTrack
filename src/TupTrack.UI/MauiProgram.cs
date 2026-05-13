using Microsoft.Extensions.Logging;
using TupTrack.Infrastructure;
using TupTrack.SensorServices;
using TupTrack.UseCases;
using TupTrack.UseCases.SensorCoordinator;
using UC = TupTrack.UseCases;
using TupTrack.UseCases.Handlers;
using MP = TupTrack.UI.Pages.MainPage;
using TupTrack.UseCases.Repositories;
using TupTrack.Infrastructure.Repositories;

namespace TupTrack.UI;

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

#if DEBUG
		builder.Logging.AddDebug();
#endif
        SQLitePCL.Batteries_V2.Init();

        var databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "tuptrack.db3");

        builder.Services.AddSingleton(new DatabaseContext(databasePath));


		// Sensors
        builder.Services.AddSingleton<ISensorService, BarometerService>();
        builder.Services.AddSingleton<ISensorService, AccelerometerService>();

		builder.Services.AddSingleton<ISensorCoordinator, SensorCoordinator>();

		// handlers
        builder.Services.AddSingleton<StartRecordingHandler>();
		builder.Services.AddSingleton<GetRecordingOptionsHandler>();
		builder.Services.AddSingleton<GetRecordingsSummaryHandler>();
        builder.Services.AddSingleton<GetRecordingDetailsHandler>();
        builder.Services.AddSingleton<FinishRecordingHandler>();

        // infrustructure
        builder.Services.AddSingleton<IRecordingRepository, RecordingRepository>();
		builder.Services.AddSingleton<IMainPageRepository, MainPageRepository>();
		builder.Services.AddSingleton<IStatisticsPageRepository, StatisticsPageRepository>();
		builder.Services.AddSingleton<IRecordingDetailsRepository, RecordingDetailsRepository>();
		builder.Services.AddSingleton<ISensorRepository, SensorRepository>();

        // UI
        builder.Services.AddSingleton<MP.MainPageViewModel>();
        builder.Services.AddSingleton<MP.MainPage>();

        builder.Services.AddTransient<TupTrack.UI.Pages.StatisticsPage.StatisticsPageViewModel>();
        builder.Services.AddTransient<TupTrack.UI.Pages.StatisticsPage.StatisticsPage>();

        builder.Services.AddTransient<TupTrack.UI.Pages.RecordingDetailsPage.RecordingDetailsPage>();
        builder.Services.AddTransient<TupTrack.UI.Pages.RecordingDetailsPage.RecordingDetailsPageViewModel>();

        return builder.Build();
	}
}
