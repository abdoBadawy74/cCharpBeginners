using System;

namespace TaskTracker
{
    internal class Program
    {
        // Global array to store tasks
        static string[] tasks = new string[100];
        static int taskCount = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("======================================");
            Console.WriteLine("   📝 Welcome to Your Task Tracker!   ");
            Console.WriteLine("======================================");

            while (true)
            {
                // Display the menu
                Console.WriteLine("\nPlease choose an option:");
                Console.WriteLine("[1] ➕ Add a New Task");
                Console.WriteLine("[2] 📋 View All Tasks");
                Console.WriteLine("[3] ✅ Mark Task as Complete");
                Console.WriteLine("[4] ❌ Remove a Task");
                Console.WriteLine("[5] 🚪 Exit");
                Console.Write("Enter your choice (1-5): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;
                    case "2":
                        ViewAllTasks();
                        break;
                    case "3":
                        MarkComplete();
                        break;
                    case "4":
                        RemoveTask();
                        break;
                    case "5":
                        Console.WriteLine("Goodbye! 👋");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("⚠️ Invalid input. Please enter a number between 1 and 5.");
                        break;
                }
            }
        }

        // Add a new task
        private static void AddTask()
        {
            Console.Write("\nEnter task title: ");
            string taskTitle = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(taskTitle))
            {
                Console.WriteLine("⚠️ Task title cannot be empty.");
                return;
            }

            tasks[taskCount] = taskTitle;
            taskCount++;
            Console.WriteLine("✅ Task added successfully!");
        }

        // View all tasks
        private static void ViewAllTasks()
        {
            Console.WriteLine("\n📋 Your Tasks:");

            if (taskCount == 0)
            {
                Console.WriteLine("No tasks added yet!");
                return;
            }

            for (int i = 0; i < taskCount; i++)
            {
                if (!string.IsNullOrEmpty(tasks[i]))
                    Console.WriteLine($"{i + 1}. {tasks[i]}");
            }
        }

        // Mark a task as complete
        private static void MarkComplete()
        {
            if (taskCount == 0)
            {
                Console.WriteLine("⚠️ No tasks available to mark complete.");
                return;
            }

            ViewAllTasks();
            Console.Write("\nEnter the task number to mark as complete: ");

            if (int.TryParse(Console.ReadLine(), out int taskNumber) && taskNumber > 0 && taskNumber <= taskCount)
            {
                if (tasks[taskNumber - 1].Contains("✅"))
                {
                    Console.WriteLine("⚠️ This task is already marked as complete.");
                }
                else
                {
                    tasks[taskNumber - 1] += " ✅ COMPLETED";
                    Console.WriteLine("🎉 Task marked as complete!");
                }
            }
            else
            {
                Console.WriteLine("⚠️ Invalid task number.");
            }
        }

        // Remove a task
        private static void RemoveTask()
        {
            if (taskCount == 0)
            {
                Console.WriteLine("⚠️ No tasks available to remove.");
                return;
            }

            ViewAllTasks();
            Console.Write("\nEnter the task number to delete: ");

            if (int.TryParse(Console.ReadLine(), out int taskNumber) && taskNumber > 0 && taskNumber <= taskCount)
            {
                Console.WriteLine($"🗑️ Task '{tasks[taskNumber - 1]}' has been removed.");
                tasks[taskNumber - 1] = string.Empty;
            }
            else
            {
                Console.WriteLine("⚠️ Invalid task number.");
            }
        }
    }
}
