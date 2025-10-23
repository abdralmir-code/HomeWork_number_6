using System;
namespace Tumakov
{
    internal class Tower
    {
        private long number_of_tower;
        private int height_tower;
        private int floor_of_tower;
        private int number_of_apartment;
        private int numbers_of_entrance;
        private static long count = 5;
        public void Get_Values(long number_of_tower, int height_tower, int floor_of_tower, int number_of_apartment, int numbers_of_entrance)
        {
            this.number_of_tower = number_of_tower;
            this.height_tower = height_tower;
            this.floor_of_tower = floor_of_tower;
            this.number_of_apartment = number_of_apartment;
            this.numbers_of_entrance = numbers_of_entrance;
        }
        public void Print_Values()
        {
            Console.WriteLine(number_of_tower);
            Console.WriteLine(height_tower);
            Console.WriteLine(floor_of_tower);
            Console.WriteLine(number_of_apartment);
            Console.WriteLine(numbers_of_entrance);
        }
        public void Generator()
        {
            Random generator = new Random();
            number_of_tower = generator.Next(1, 1000000);
            count++;
            count = number_of_tower;
            Console.WriteLine(count);
        }
        // Пусть 1 этаж = 2 метра, соответственно высота дома = этажи * 2
        // Пусть в подъезде 4 квартиры на этаже
        // Пусть на этаже 4 квартиры
        public void Calculate_Apartment()
        {
            Console.Write("Введите количество  этажей в доме(для подсчёта высоты дома): ");
            string input_numbers_of_apartment = Console.ReadLine();
            if (long.TryParse(input_numbers_of_apartment, out long output_numbers_of_apartment))
            {
                Console.WriteLine($"Высота дома равна {output_numbers_of_apartment * 2} метров");
            }
            Console.Write("Введите количество  этажей в доме(для подсчёта квартир дома): ");
            string input_floor_of_tower = Console.ReadLine();
            if (long.TryParse(input_floor_of_tower, out long output_floor_of_tower))
            {
                Console.WriteLine($"Количество квартир в доме равно {4 * output_floor_of_tower}");
            }
            Console.Write("Введите количество подъездов: ");
            string input_numbers_of_entrance = Console.ReadLine();
            if (long.TryParse(input_numbers_of_entrance, out long output_numbers_of_entrance))
            {
                Console.WriteLine($"Количество квартир в подъезде равно {output_numbers_of_entrance * 4}");
            }
        }
    }
}
