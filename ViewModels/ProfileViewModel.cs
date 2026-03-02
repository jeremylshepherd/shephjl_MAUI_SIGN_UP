using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace shephjl_MAUI_SIGN_UP.ViewModels
{
    [QueryProperty(nameof(Username), "Username")]
    [QueryProperty(nameof(Email), "Email")]
    public class ProfileViewModel : INotifyPropertyChanged
    {
        public string Username
        {
            get => field;
            set
            {
                field = Uri.UnescapeDataString(value ?? string.Empty);
                OnPropertyChanged();
            }
        }

        public string Email
        {
            get => field;
            set
            {
                field = Uri.UnescapeDataString(value ?? string.Empty);
                OnPropertyChanged();
            }
        }

        public ICommand SignOutCommand { get; }

        public ProfileViewModel()
        {
            SignOutCommand = new Command(async () => await SignOut());
        }

        private async Task SignOut()
        {
            await Shell.Current.GoToAsync("//SignupPage");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = null
        )
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }
    }
}