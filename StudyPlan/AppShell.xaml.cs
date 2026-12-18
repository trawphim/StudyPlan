using StudyPlan.Pages;

namespace StudyPlan;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("add", typeof(AddTaskPage));
        Routing.RegisterRoute("details", typeof(TaskDetailsPage));
    }
}
