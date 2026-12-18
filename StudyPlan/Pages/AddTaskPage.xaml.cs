using StudyPlan.Models;
using StudyPlan.Services;

namespace StudyPlan.Pages;

public partial class AddTaskPage : ContentPage
{
    public AddTaskPage()
    {
        InitializeComponent();
        DeadlinePicker.Date = DateTime.Today.AddDays(1);
    }

    private async void OnSave(object? s, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            ErrorLabel.Text = "Введите название задачи";
            ErrorLabel.IsVisible = true;
            return;
        }
        try
        {
            await FakeTaskService.Instance.AddAsync(new TaskItem
            {
                Title = TitleEntry.Text.Trim(),
                Course = string.IsNullOrWhiteSpace(CourseEntry.Text) ? "Без предмета" : CourseEntry.Text.Trim(),
                Description = DescEditor.Text ?? "",
                Deadline = DeadlinePicker.Date
            });
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
        }
    }

    private async void OnCancel(object? s, EventArgs e) => await Shell.Current.GoToAsync("..");
}
