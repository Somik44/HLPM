using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_4
{
    public class Task_3
    {
        public static void Start()
        {
            BankAccount account = new BankAccount();

            account.Overdraft += BankNotifications.ShowWarning;
            account.BalanceChanged += BankNotifications.ShowBalance;

            account.Deposit(1000);
            account.Withdraw(300);
            account.Withdraw(900);
            account.Deposit(500);
            account.Withdraw(2000);

            Console.WriteLine($"Итоговый баланс: {account.GetBalance()} руб.");
        }

    }

    public interface IBankAccount
    {
        void Deposit(decimal amount);

        void Withdraw(decimal amount);

        decimal GetBalance();
    } 

    public class BankAccount : IBankAccount
    {
        private decimal Balance;

        public event OverdraftEventHandler Overdraft;

        public event BalanceChangedEventHandler BalanceChanged;

        public BankAccount()
        {
            Balance = 0;
        }

        public decimal GetBalance()
        {
            return Balance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма не зачислена. Сумма должна быть больше 0.");
                return;
            }
            Balance += amount;

            BalanceChanged?.Invoke(Balance);
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма должна быть больше 0.");
                return;
            }
            if (amount > Balance)
            {
                Overdraft?.Invoke(amount - Balance);
                return;
            }
            Balance -= amount;

            BalanceChanged?.Invoke(Balance);
        }

    }

    public delegate void OverdraftEventHandler(decimal overdraftAmount);

    public delegate void BalanceChangedEventHandler(decimal newBalance);

    public class BankNotifications
    {
        public static void ShowWarning(decimal amount)
        {
            Console.WriteLine(
                $"Недостаточно средств! Превышение: {amount} руб.");
        }

        public static void ShowBalance(decimal newBalance)
        {
            Console.WriteLine(
                $"Баланс изменен. Новый баланс: {newBalance} руб.");
        }
    }

}
