using todolist.Models;
using System.Text.Json;

namespace todolist.Services;


interface ITodoList
{
    List<TodoItem> GetAll();

    TodoItem Add(string title);

    TodoItem? SetComplete(int id);

    Task<bool> Save();

    Task<bool> Load();
}

class TodoListService : ITodoList
{
    const string filePath = "./Todo.txt";
    private List<TodoItem> _list = new();

    public List<TodoItem> GetAll()
    {
        return _list;
    }

    public TodoItem Add(string title)
    {
        var item = new TodoItem(_list.Count, title);
        _list.Add(item);
        return item;
    }

    public TodoItem? SetComplete(int id)
    {
        var target = (from i in _list where i.Id == id select i).FirstOrDefault();
        if (target != null)
        {
            var index = _list.IndexOf(target);
            _list[index] = target with { IsComplete = true };

            return target;
        }
        return null;
    }

    public async Task<bool> Save()
    {
        try
        {

            string text = JsonSerializer.Serialize(_list);

            await File.WriteAllTextAsync(filePath, text);

            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine($"{e}");
            return false;
        }

    }

    public async Task<bool> Load()
    {
        try
        {
            string text = await File.ReadAllTextAsync(filePath);
            _list = JsonSerializer.Deserialize<List<TodoItem>>(text) ?? new();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine($"{e}");

            return false;
        }
    }
}