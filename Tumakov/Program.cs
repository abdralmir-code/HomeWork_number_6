using System;
namespace Tumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание номер 7.1
            Console.WriteLine("Задание номер 7.1");
            Bank1 bank1 = new Bank1();
            bank1.Read(123456789, 5000);
            bank1.Write();
            // Задание номер 7.2
            Console.WriteLine("Задание номер 7.2");
            Bank2 bank2 = new Bank2();
            bank2.Read(bank2.GetCounter(), 5000);
            bank2.Write();
            // Задание номер 7.3
            Console.WriteLine("Задание номер 7.3");
            Bank3 bank3 = new Bank3();
            bank3.Get_balance();
            bank3.Put_balance();
            // Задание номер 7.4
            Console.WriteLine("Задание номер 7.4");
            Tower tower = new Tower();
            tower.Generator();
            tower.Get_Values(1, 10, 5, 20, 2);
            tower.Print_Values();
            tower.Calculate_Apartment();
        }

    }
}
