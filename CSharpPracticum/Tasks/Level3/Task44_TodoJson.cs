using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 44: Мини-проект Todo List + JSON.</summary>
public sealed class Task44_TodoJson : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Мини-проект Todo List + JSON";
    /// <inheritdoc />
    public override string Description => "CRUD для задач с сохранением в tasks.json.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        var repo=new TaskRepository("tasks.json");var service=new TaskService(repo);bool run=true;while(run){Console.WriteLine("1 Добавить  2 Все  3 Выполнить  4 Удалить  0 Выход");string choice=Console.ReadLine()??"";try{switch(choice){case "1":Console.Write("Название: ");service.Add(Console.ReadLine()??"");break;case "2":foreach(var item in service.All())Console.WriteLine($"{item.Id}. [{(item.IsDone?"x":" ")}] {item.Title}");break;case "3":Console.Write("ID: ");service.Complete(int.Parse(Console.ReadLine()??""));break;case "4":Console.Write("ID: ");service.Remove(int.Parse(Console.ReadLine()??""));break;case "0":run=false;break;default:Console.WriteLine("Неизвестная команда");break;}}catch(Exception e){Console.WriteLine($"Ошибка: {e.Message}");}}
    }

    private sealed class TaskItem
    {
        public TaskItem() { }
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool IsDone { get; set; }
    }

    private sealed class TaskRepository(string path)
    {
        private readonly string _path = path;
        public List<TaskItem> Load()
        {
            if (!File.Exists(_path)) return new List<TaskItem>();
            try { return JsonSerializer.Deserialize<List<TaskItem>>(File.ReadAllText(_path)) ?? new List<TaskItem>(); }
            catch (JsonException) { return new List<TaskItem>(); }
        }
        public void Save(List<TaskItem> items) => File.WriteAllText(_path, JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));
    }

    private sealed class TaskService
    {
        private readonly TaskRepository _repository;
        private readonly List<TaskItem> _items;
        private int _next;
        public TaskService(TaskRepository repository)
        {
            _repository = repository;
            _items = repository.Load();
            _next = _items.Count == 0 ? 1 : _items.Max(item => item.Id) + 1;
        }
        public IEnumerable<TaskItem> All() => _items;
        public void Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Название не должно быть пустым.");
            _items.Add(new TaskItem { Id = _next++, Title = title.Trim() });
            _repository.Save(_items);
        }
        public void Complete(int id)
        {
            TaskItem item = _items.FirstOrDefault(x => x.Id == id) ?? throw new KeyNotFoundException("Задача не найдена.");
            item.IsDone = true; _repository.Save(_items);
        }
        public void Remove(int id)
        {
            int removed = _items.RemoveAll(x => x.Id == id);
            if (removed == 0) throw new KeyNotFoundException("Задача не найдена.");
            _repository.Save(_items);
        }
    }
}
