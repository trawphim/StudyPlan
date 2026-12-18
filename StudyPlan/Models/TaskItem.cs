namespace StudyPlan.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Course { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime Deadline { get; set; }
    public bool Done { get; set; }

    public string Subtitle =>
        Course + " • до " + Deadline.ToString("dd.MM.yyyy") + (Done ? " • выполнено" : "");
}
