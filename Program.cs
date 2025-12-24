using todolist.Models;
using todolist.Services;

var service = new TodoListService();
await service.Load();
Console.WriteLine($"Load successful");


while (true)
{
    Console.WriteLine($"1. Add | 2. Complete | 3. All | 4. Save | 5. Exit");

    var prompt = Console.ReadLine();

    switch (prompt)
    {
        case "1":
            {
                Console.WriteLine($"Please input title");
                var title = Console.ReadLine();
                service.Add(title);
                break;
            }
        case "2":
            {
                var s = Console.ReadLine();
                service.SetComplete(int.Parse(s));
                break;
            }
        case "3":
            {
                var list = service.GetAll();
                foreach (var i in list)
                {
                    Console.WriteLine($"{i.Id} - {i.Title} - {(i.IsComplete ? "Done" : "Ready")}");

                }
                break;
            }
        case "4":
            {
                await service.Save();
                Console.WriteLine($"Save successful");

                break;
            }
    }

    if (prompt == "5")
    {
        break;
    }
}


