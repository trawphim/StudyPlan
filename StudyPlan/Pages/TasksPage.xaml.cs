using StudyPlan.Models;
using StudyPlan.Services;

namespace StudyPlan.Pages;

public partial class TasksPage : ContentPage
{
    public TasksPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        ErrorLabel.IsVisible = false;
        RetryButton.IsVisible = false;
        List.ItemsSource = null;
        Loading.IsRunning = true;
        try
        {
            List.ItemsSource = await FakeTaskService.Instance.GetAllAsync();
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
            RetryButton.IsVisible = true;
        }
        finally { Loading.IsRunning = false; }
    }

    private async void OnRetry(object? s, EventArgs e) => await LoadAsync();

    private async void OnAdd(object? s, EventArgs e) => await Shell.Current.GoToAsync("add");

    private async void OnSelected(object? s, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is TaskItem t)
        {
            List.SelectedItem = null;
            await Shell.Current.GoToAsync($"details?id={t.Id}");
        }
    }
}
