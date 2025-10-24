using EcoLogist.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EcoLogist.Services
{
    public static class DataService
    {
        public static List<User> Users = new List<User>
    {
        new User { Username = "operator", Password = "123", Role = "Оператор", DisplayName = "Оператор Петров" },
        new User { Username = "driver1", Password = "123", Role = "Водитель", DisplayName = "Водитель Иванов" },
        new User { Username = "driver2", Password = "123", Role = "Водитель", DisplayName = "Водитель Сидоров" }
    };

        public static List<Task> Tasks = new List<Task>();
        private static int _taskIdCounter = 1;

        static DataService()
        {
            Tasks.Add(new Task
            {
                Id = _taskIdCounter++,
                Address = "ул. Ленина, 15",
                Date = DateTime.Now.AddDays(1),
                Driver = "Водитель Иванов",
                Status = "Ожидает",
                Notes = "Обычный вывоз",
                CreatedDate = DateTime.Now
            });
        }

        public static void CreateTask(Task task)
        {
            task.Id = _taskIdCounter++;
            task.CreatedDate = DateTime.Now;
            task.Status = "Ожидает";
            Tasks.Add(task);
        }

        public static void UpdateTask(Task updatedTask)
        {
            var task = Tasks.FirstOrDefault(t => t.Id == updatedTask.Id);
            if (task != null)
            {
                task.FillPercentage = updatedTask.FillPercentage;
                task.Incident = updatedTask.Incident;
                task.Status = updatedTask.Status;
                task.CompletedDate = updatedTask.CompletedDate;
            }
        }
    }
}