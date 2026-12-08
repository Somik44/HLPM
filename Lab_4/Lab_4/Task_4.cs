using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_4
{
    public class Task_4
    {
        public static void Start()
        {
            Employee employee1 = new Employee();
            Employee employee2 = new Employee();

            employee1.WorkPerformed += EmployeeNotifications.ShowTotalWork;
            employee1.BreakTaken += EmployeeNotifications.ShowTotalRest;

            employee2.WorkPerformed += EmployeeNotifications.ShowTotalWork;
            employee2.BreakTaken += EmployeeNotifications.ShowTotalRest;

            Console.WriteLine("Сотрудник 1:");
            employee1.Work(8);
            employee1.TakeBreak(30);

            Console.WriteLine();

            Console.WriteLine("Сотрудник 2:");
            employee2.Work(6);
            employee2.TakeBreak(45);
        }
    }

    public interface IEmployee
    {
        void Work(int hours);
        void TakeBreak(int minutes);
    }

    public class Employee : IEmployee
    {
        private int TotalWorkHours;
        private int TotalRestHours;

        public event WorkPerformedEventHandler WorkPerformed;
        public event BreakTakenEventHandler BreakTaken;

        public Employee() 
        { 
            TotalWorkHours = 0;
            TotalRestHours = 0;
        }

        public void Work(int hours)
        {
            TotalWorkHours += hours;
            WorkPerformed?.Invoke(hours);
        }
        public void TakeBreak(int minutes)
        {
            TotalRestHours += minutes;
            BreakTaken?.Invoke(minutes);
        }
    }


    public delegate void WorkPerformedEventHandler(int hours);
    public delegate void BreakTakenEventHandler(int minutes);

    public class EmployeeNotifications
    {
        public static void ShowTotalWork(int hours)
        {
            Console.WriteLine(
                $"В {DateTime.Now} зарегестрировано {hours} часов работы");
        }

        public static void ShowTotalRest(int minutes)
        {
            Console.WriteLine(
                $"В {DateTime.Now} зарегестрировано {minutes} минут отдыха");
        }
    }
}
