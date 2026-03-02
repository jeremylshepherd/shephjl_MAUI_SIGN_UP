using shephjl_MAUI_SIGN_UP.ViewModels;

namespace shephjl_MAUI_SIGN_UP.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
            BindingContext = new ProfileViewModel();
        }
    }
}