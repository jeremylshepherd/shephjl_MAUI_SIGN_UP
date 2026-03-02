using Microsoft.Extensions.Logging;
using shephjl_MAUI_SIGN_UP.ViewModels;
using shephjl_MAUI_SIGN_UP.Views;

namespace shephjl_MAUI_SIGN_UP;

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
		builder.Services.AddSingleton<SignupViewModel>();
		builder.Services.AddSingleton<SignupPage>();
		builder.Services.AddSingleton<ProfileViewModel>();

		builder.Services.AddTransient<ProfilePage>();
		
#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
