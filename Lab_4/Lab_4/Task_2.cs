using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Lab_4
{
    public class Task_2
    {
        public static void Start()
        {
            TaskManager manager = new TaskManager();

            NotificationService notification = new NotificationService();

            manager.TaskCompleted += notification.TaskCompletedNotification;

            MyTask[] tasks = new MyTask[3]
            {
                new MyTask("Изучить С#", "Изучить Классы"),
                new MyTask("Изучить C#", "Изучить делегаты"),
                new MyTask("Изучить С#", "Сделать ДЗ")
            };

            for (int i = 0; i < tasks.Length; i++) {
                for (int j = 3; j > 0; j--)
                {
                    Console.WriteLine(j);
                    Thread.Sleep(1000);
                }

                manager.CompleteTask(tasks[i]);
            }
        }
    }


    public delegate void TaskCompletedHandler(MyTask task);


    public class TaskManager
    {
        public event TaskCompletedHandler TaskCompleted;

        public void CompleteTask(MyTask task)
        {
            task.IsCompleted = true;
            TaskCompleted?.Invoke(task);
        }
    }

    public class NotificationService
    {
        public void TaskCompletedNotification(MyTask task)
        {
            Console.WriteLine($"Задача {task.Name}: \"{task.Description}\" выполнена!");
        }
    }

    public class MyTask
    {
        public string Name;
        public string Description;
        public bool IsCompleted;

        public MyTask(string Name, string Description)
        {
            this.Name = Name;
            this.Description = Description;
            this.IsCompleted = false;
        }
    }
}
