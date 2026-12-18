namespace StudyPlan.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage() => InitializeComponent();

    private async void OnLogin(object? sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim() ?? "";
        var pass = PasswordEntry.Text ?? "";

        if (!email.Contains('@') || !email.Contains('.'))
            { Show("Введите корректный email"); return; }
        if (pass.Length < 4)
            { Show("Пароль должен быть не короче 4 символов"); return; }

        ErrorLabel.IsVisible = false;
        await Shell.Current.GoToAsync("//main/tasks");

        void Show(string msg) { ErrorLabel.Text = msg; ErrorLabel.IsVisible = true; }
    }
}
