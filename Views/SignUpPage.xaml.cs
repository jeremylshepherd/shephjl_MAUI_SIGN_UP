using shephjl_MAUI_SIGN_UP.ViewModels;

namespace shephjl_MAUI_SIGN_UP.Views
{
    public partial class SignupPage : ContentPage
    {
        public SignupPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            
            if (BindingContext is SignupViewModel viewModel)
            {
                viewModel.ResetForm();  // No mention of persisting user in instructions, so just resetting 
            }
        }
    }
}