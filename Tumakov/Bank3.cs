using System;
namespace Tumakov
{
    internal class Bank3
    {
        private long number_account;
        private long balance;
        enum TypeAccount
        {
            savings,
            current
        }
        public void Read(long number_account, long balance)
        {
            this.number_account = number_account;
            this.balance = balance;
        }
        public void Write()
        {
            Console.WriteLine($"Номер счёта: {number_account}");
            Console.WriteLine($"Баланс: {balance}");
            Console.WriteLine($"Тип счёта: {TypeAccount.current}");
        }
        public void Get_balance()
        {
            Console.Write("Введите сумму, которую хотите снять: ");
            string take_off = Console.ReadLine();
            if ((long.TryParse(take_off, out long number1)) && (number1 > 5000))
            {
                Console.WriteLine("Недостаточно средств для вывода!");
            }
            else
            {
                Console.WriteLine($"Деньги сняты, ваш остаток {5000 - number1}");
            }
        }
        public void Put_balance()
        {
            Console.Write("Введите сумму, которую вы хотите ввести: ");
            string put_on = Console.ReadLine();
            if (long.TryParse(put_on, out long number2))
            {
                Console.WriteLine($"Деньги зачислены, ваш баланс: {number2 + 5000}\n");
            }
        }
    }
}
