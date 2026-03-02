using shephjl_MAUI_SIGN_UP.Views;

namespace shephjl_MAUI_SIGN_UP;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		
		Routing.RegisterRoute("ProfilePage", typeof(ProfilePage));
		
	}
}
