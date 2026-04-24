using System;
// taskkill /IM TaskListManager.exe /F
using System.Collections.Generic;

class Program
{
    static List<string> tasks = new List<string>();

    // Function 1
    static void AddTask()
    {
        Console.Write("Enter task name: ");
        string taskName = Console.ReadLine();

        tasks.Add(taskName);
        Console.WriteLine("Task added successfully!");
    }

    // Function 2
  static void ViewTasks()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks available.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("\nYour Tasks:");


    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {tasks[i]}");
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

    // Main LAST me
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== Simple Task List Manager =====");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Exit");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            if (choice == "1")
                AddTask();
            else if (choice == "2")
                ViewTasks();
            else if (choice == "3")
                break;
            else
                Console.WriteLine("Invalid option");
        }
    }
}