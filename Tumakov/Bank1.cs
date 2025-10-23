using System;
namespace Tumakov
{
    internal class Bank1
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
            Console.WriteLine($"Тип счёта: {TypeAccount.current}\n");
        }
    }
}
