using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace shephjl_MAUI_SIGN_UP.ViewModels
{
    public class SignupViewModel : INotifyPropertyChanged
    {
        public string Username
        {
            get => field;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public string Email
        {
            get => field;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => field;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public string ConfirmPassword
        {
            get => field;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => field;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public bool HasError
        {
            get => field;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public ICommand SignUpCommand { get; }

        public SignupViewModel()
        {
            SignUpCommand = new Command(async () => await SignUp());
        }

        private async Task SignUp()
        {
            HasError = false;
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Username))
            {
                ShowError("Username is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                ShowError("Email is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ShowError("Password is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ShowError("Please confirm your password.");
                return;
            }

            if (Password != ConfirmPassword)
            {
                ShowError("Passwords do not match.");
                return;
            }

            await Shell.Current.GoToAsync(
                $"ProfilePage?Username={Uri.EscapeDataString(Username)}" +
                $"&Email={Uri.EscapeDataString(Email)}"
            );
        }

        private void ShowError(string message)
        {
            ErrorMessage = message;
            HasError = true;
        }

        public void ResetForm()
        {
            Username = string.Empty;
            Email = string.Empty;
            Password = string.Empty;
            ConfirmPassword = string.Empty;
            ErrorMessage = string.Empty;
            HasError = false;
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