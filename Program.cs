using System;

namespace firstApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var todo = new ToDoList();

            while (true)
            {
                Console.WriteLine("\n--- To-Do List Menu ---");
                Console.WriteLine("1) Add task");
                Console.WriteLine("2) View tasks");
                Console.WriteLine("3) Mark task as completed");
                Console.WriteLine("4) Exit");
                Console.Write("Choose an option (1-4): ");

                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        todo.AddTask();
                        break;
                    case "2":
                        todo.ViewTasks();
                        break;
                    case "3":
                        todo.ViewTasks();
                        todo.CompleteTask();
                        break;
                    case "4":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please enter 1, 2, 3 or 4.");
                        break;
                }
            }
        }
    }
}
