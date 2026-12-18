using StudyPlan.Services;

namespace StudyPlan.Pages;

public partial class CalendarPage : ContentPage
{
    public CalendarPage()
    {
        InitializeComponent();
        Picker.Date = DateTime.Today;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async void OnDateSelected(object? s, DateChangedEventArgs e) => await LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            var all = await FakeTaskService.Instance.GetAllAsync();
            List.ItemsSource = all.Where(t => t.Deadline.Date == Picker.Date.Date).ToList();
            ErrorLabel.IsVisible = false;
        }
        catch (Exception ex)
        {
            List.ItemsSource = null;
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
        }
    }
}
