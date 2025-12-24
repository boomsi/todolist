namespace todolist.Models;

record TodoItem(int Id, string Title, bool IsComplete = false);