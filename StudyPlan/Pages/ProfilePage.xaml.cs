using StudyPlan.Services;

namespace StudyPlan.Pages;

public partial class ProfilePage : ContentPage
{
    public ProfilePage() => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        OfflineSwitch.IsToggled = FakeTaskService.Instance.Offline;
    }

    private void OnOfflineToggled(object? s, ToggledEventArgs e) =>
        FakeTaskService.Instance.Offline = e.Value;

    private async void OnLogout(object? s, EventArgs e) => await Shell.Current.GoToAsync("//login");
}
