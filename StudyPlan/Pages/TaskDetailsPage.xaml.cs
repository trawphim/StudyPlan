using StudyPlan.Services;

namespace StudyPlan.Pages;

public partial class TaskDetailsPage : ContentPage, IQueryAttributable
{
    private int _id;

    public TaskDetailsPage() => InitializeComponent();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _id = int.Parse(query["id"].ToString()!);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            var t = await FakeTaskService.Instance.GetAsync(_id);
            if (t == null) { ErrorLabel.Text = "Задача не найдена"; ErrorLabel.IsVisible = true; return; }
            TitleLabel.Text = t.Title;
            InfoLabel.Text = t.Subtitle;
            DescLabel.Text = string.IsNullOrWhiteSpace(t.Description) ? "Описания нет" : t.Description;
            StatusLabel.Text = t.Done ? "Статус: выполнено" : "Статус: в работе";
            ToggleButton.Text = t.Done ? "Вернуть в работу" : "Отметить выполненной";
            ErrorLabel.IsVisible = false;
        }
        catch (Exception ex) { ErrorLabel.Text = ex.Message; ErrorLabel.IsVisible = true; }
    }

    private async void OnToggle(object? s, EventArgs e)
    {
        try { await FakeTaskService.Instance.ToggleAsync(_id); await LoadAsync(); }
        catch (Exception ex) { ErrorLabel.Text = ex.Message; ErrorLabel.IsVisible = true; }
    }

    private async void OnDelete(object? s, EventArgs e)
    {
        if (!await DisplayAlert("Удаление", "Удалить задачу?", "Да", "Нет")) return;
        try { await FakeTaskService.Instance.DeleteAsync(_id); await Shell.Current.GoToAsync(".."); }
        catch (Exception ex) { ErrorLabel.Text = ex.Message; ErrorLabel.IsVisible = true; }
    }

    private async void OnBack(object? s, EventArgs e) => await Shell.Current.GoToAsync("..");
}
