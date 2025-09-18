using System;

namespace firstApp
{
    public class ToDoList
    {
        private string[] tasks = new string[10];
        private bool[] completed = new bool[10];
        private int taskCount = 0;

        public void AddTask()
        {
            if (taskCount >= tasks.Length)
            {
                Console.WriteLine("Task list is full (max 10 tasks).");
                return;
            }

            Console.Write("Enter a new task: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Empty task not added.");
                return;
            }

            tasks[taskCount] = input.Trim();
            completed[taskCount] = false;
            taskCount++;
            Console.WriteLine("Task added.");
        }

        public void ViewTasks()
        {
            if (taskCount == 0)
            {
                Console.WriteLine("No tasks added yet.");
                return;
            }

            Console.WriteLine("\nYour tasks:");
            for (int i = 0; i < taskCount; i++)
            {
                string status = completed[i] ? "[Done]" : "[ ]";
                Console.WriteLine($"{i + 1}. {status} {tasks[i]}");
            }
        }

        public void CompleteTask()
        {
            if (taskCount == 0)
            {
                Console.WriteLine("No tasks to complete.");
                return;
            }

            Console.Write("Enter the task number to mark as completed: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int taskNumber))
            {
                Console.WriteLine("Invalid input. Please enter a numeric task number.");
                return;
            }

            Console.WriteLine($"[DEBUG] taskNumber = {taskNumber}");

            if (taskNumber < 1 || taskNumber > taskCount)
            {
                Console.WriteLine($"Error: task number {taskNumber} is out of range. Enter a number between 1 and {taskCount}.");
                return;
            }

            int index = taskNumber - 1;
            if (completed[index])
            {
                Console.WriteLine($"Task {taskNumber} is already completed.");
            }
            else
            {
                completed[index] = true;
                Console.WriteLine($"Task {taskNumber} marked as completed.");
            }
        }
    }
}
