using System.Windows.Input;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using SignUpWorkout.Helpers;

namespace SignUpWorkout.ViewModels;

public class SignUpViewModel : ViewModelBase
{
    private string? _firstName;
    private string? _lastName;
    private string? _email;
    private string? _password;
    private string? _mobile;
    private bool _entryAsPassword;
    private string? _passwordIconCode;

    public ICommand ShowPasswordCommand { get; }
    public ICommand SignUpCommand { get; }

    public SignUpViewModel()
    {
        _entryAsPassword = true;
        _passwordIconCode = FontHelper.CLOSED_EYE_ICON;

        ShowPasswordCommand = new Command(TogglePasswordButton);
        SignUpCommand = new Command(SignUp, Validate);
    }

    public string? FirstName
    {
        get => _firstName;
        set
        {
            if (_firstName != value)
            {
                _firstName = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string? LastName
    {
        get => _lastName;
        set
        {
            if (_lastName != value)
            {
                _lastName = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string? UserEmail
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string? UserPassword
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string? Mobile
    {
        get => _mobile;
        set
        {
            if (_mobile != value)
            {
                _mobile = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public bool EntryAsPassword
    {
        get => _entryAsPassword;
        set
        {
            if (_entryAsPassword != value)
            {
                _entryAsPassword = value;
                OnPropertyChanged();
            }
        }
    }

    public string? PasswordIconCode
    {
        get => _passwordIconCode;
        set
        {
            if (_passwordIconCode != value)
            {
                _passwordIconCode = value;
                OnPropertyChanged();
            }
        }
    }

    private void TogglePasswordButton()
    {
        EntryAsPassword = !EntryAsPassword;
        PasswordIconCode = EntryAsPassword
            ? FontHelper.CLOSED_EYE_ICON
            : FontHelper.OPEN_EYE_ICON;
    }

    private async void SignUp()
    {
        await Toast.Make("SignUp new user", ToastDuration.Short, 14).Show();
    }

    private bool Validate()
    {
        var fnameOK = !string.IsNullOrEmpty(FirstName);
        var lnameOK = !string.IsNullOrEmpty(LastName);
        var emailOK = !string.IsNullOrEmpty(UserEmail);
        var passOK = !string.IsNullOrEmpty(UserPassword) && UserPassword.Length > 5;
        var mobileOK = !string.IsNullOrEmpty(Mobile) && Mobile.Length == 10;

        return fnameOK && lnameOK && emailOK && passOK && mobileOK;
    }
}