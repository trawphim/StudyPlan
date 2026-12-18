using StudyPlan.Models;

namespace StudyPlan.Services;

// Фейковый сервис: имитирует работу сервера (задержка, ошибка "нет сети").
public class FakeTaskService
{
    public static FakeTaskService Instance { get; } = new();

    public bool Offline { get; set; }

    private readonly List<TaskItem> _tasks = new()
    {
        new TaskItem { Id = 1, Title = "Лабораторная №3", Course = "Базы данных", Description = "Написать SQL-запросы и оформить отчёт.", Deadline = DateTime.Today.AddDays(2) },
        new TaskItem { Id = 2, Title = "Курсовая: введение", Course = "Алгоритмы", Description = "Описать цель и задачи работы.", Deadline = DateTime.Today.AddDays(7) },
        new TaskItem { Id = 3, Title = "Подготовка к зачёту", Course = "Мобильная разработка", Description = "Повторить темы семестра.", Deadline = DateTime.Today.AddDays(14) },
    };

    private async Task Fake(int ms = 500)
    {
        await Task.Delay(ms);
        if (Offline) throw new Exception("Нет соединения с сервером. Проверьте интернет.");
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        await Fake();
        return _tasks.OrderBy(t => t.Deadline).ToList();
    }

    public async Task<TaskItem?> GetAsync(int id)
    {
        await Fake(300);
        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    public async Task AddAsync(TaskItem task)
    {
        await Fake(300);
        task.Id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
        _tasks.Add(task);
    }

    public async Task ToggleAsync(int id)
    {
        await Fake(300);
        var t = _tasks.FirstOrDefault(x => x.Id == id);
        if (t != null) t.Done = !t.Done;
    }

    public async Task DeleteAsync(int id)
    {
        await Fake(300);
        _tasks.RemoveAll(t => t.Id == id);
    }
}
