using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ToDo_App
{
    public static class TodoList
    {
        const string fileName = "Tasks.json";
        private static List<TodoItem> items = new List<TodoItem>();
        public static void Add(string title, int priority = 1)
        {
            items.Add(new TodoItem(title, priority));
            SaveTasks(items);
        }

        public static void Complete(int index)
        {
            if (index > 0 && index <= items.Count)
            {
                items[index - 1].Complete();
                SaveTasks(items);
            }
            else
            {
                Console.WriteLine("Invalid task number.");
            }
         
        }

        public static void Show()
        {
            for (int i = 0; i < items.Count; i++)
            {
                string status = items[i].IsDone ? "x" : " "; 

                Console.WriteLine($"{i + 1}. [{status}] {items[i].Title} Priority : {items[i].Priority}");
            }
        }
        private static void SaveTasks(List<TodoItem> tasks)
        {
            try {
                var json = JsonSerializer.Serialize(tasks);
                File.WriteAllText(fileName, json);
            }
            catch (Exception ex){
                Console.WriteLine($"Error saving tasks: {ex.Message}");
            }
           
        }
        public static bool LoadTasks()
        {
            try {
                if (File.Exists(fileName))
                {
                    var content = File.ReadAllText(fileName);
                    var data = JsonSerializer.Deserialize<List<TodoItem>>(content);
                    items = data ?? new List<TodoItem>();
                }
                return true;
            }
            catch (Exception ex) {
                Console.WriteLine($"Error loading tasks: {ex.Message}");
                return false;
            }
            
        }
    }
}
