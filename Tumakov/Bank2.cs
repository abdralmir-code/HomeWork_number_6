using System;
namespace Tumakov
{
    internal class Bank2
    {
        private long number_account;
        private long balance;
        private static int counter = 0;
        enum TypeAccount
        {
            savings,
            current
        }
        public void Read(long number_account, long balance)
        {
            this.number_account = counter;
            this.balance = balance;
        }
        public void Write()
        {
            Console.WriteLine($"Номер счёта: {number_account}");
            Console.WriteLine($"Баланс: {balance}");
            Console.WriteLine($"Тип счёта: {TypeAccount.savings}\n");
        }
        public int GetCounter()
        {
            Random generator = new Random();
            return counter += generator.Next(123456789, 678910111);
        }
    }
}
