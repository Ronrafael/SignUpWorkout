using SignUpWorkout.ViewModels;

namespace SignUpWorkout.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
        BindingContext = new SignUpViewModel();
    }
}