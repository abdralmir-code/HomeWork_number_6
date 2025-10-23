using System;
namespace Latypova
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 7.5");
            HeadChef headChef1 = new HeadChef("Иван Петров", 45, 20, "Французская кухня", 10, "La Belle Cuisine");
            HeadChef headChef2 = new HeadChef("Мария Сидорова", 38, "Итальянская кухня");
            SousChef sousChef1 = new SousChef("Алексей Смирнов", 32, 8, "Азиатская кухня", "Иван Петров", true);
            SousChef sousChef2 = new SousChef("Ольга Николаева", 28, "Средиземноморская кухня");
            PastryChef pastryChef1 = new PastryChef("Анна Васильева", 30, 6, "Кондитерское дело", "Тирамису", 150);
            PastryChef pastryChef2 = new PastryChef("Дмитрий Козлов", 25);
            Chef[] allChefs = { headChef1, sousChef1, pastryChef1 };
            foreach (Chef chef in allChefs)
            {
                chef.IntroduceYourself();
                Console.WriteLine();
            }
            Console.WriteLine("\n РАБОТА ГЛАВНОГО ШЕФА (класс HeadChef)");
            headChef1.DisplayInfo();
            Console.WriteLine();
            headChef1.PrepareSpecialDish();
            headChef1.ManageTeam();
            headChef1.CreateMenu();
            headChef1.CheckQuality();
            headChef1.HireEmployee("Петр Иванов");
            headChef1.ConductMeeting();
            headChef1.CookDish("Утиная грудка с апельсиновым соусом");
            headChef1.TakeBreak();
            Console.WriteLine("\nДемонстрация работы СУ-ШЕФА (класс SousChef)");
            sousChef1.DisplayInfo();
            Console.WriteLine();
            sousChef1.PrepareSpecialDish();
            sousChef1.HelpHeadChef();
            sousChef1.TrainJuniors();
            sousChef1.ManageKitchen();
            sousChef1.CheckIngredients();
            sousChef1.CoordinateWork();
            sousChef1.AttendCookingClass("Продвинутая техника нарезки");
            sousChef1.CookDish("Суши-роллы");
            pastryChef1.DisplayInfo();
            Console.WriteLine();
            pastryChef1.PrepareSpecialDish();
            pastryChef1.MakeDough();
            pastryChef1.BakePastry();
            pastryChef1.PrepareFrosting();
            pastryChef1.DecorateDesert();
            pastryChef1.CreateWeddingCake(5);
            pastryChef1.CookDish("Эклеры");
            Console.WriteLine("\nИзменяем размер команды главного шефа:");
            Console.WriteLine("Было: " + headChef1.TeamSize + " человек");
            headChef1.TeamSize = 11;
            Console.WriteLine("Стало: " + headChef1.TeamSize + " человек");
            Console.WriteLine("\nИзменяем возраст су-шефа:");
            Console.WriteLine("Было: " + sousChef1.Age + " лет");
            sousChef1.Age = 33;
            Console.WriteLine("Стало: " + sousChef1.Age + " лет");
            Console.WriteLine("\nИзменяем любимый десерт кондитера:");
            Console.WriteLine("Было: " + pastryChef1.FavoriteDessert);
            pastryChef1.FavoriteDessert = "Наполеон";
            Console.WriteLine("Стало: " + pastryChef1.FavoriteDessert);
            headChef2.DisplayInfo();
            Console.WriteLine();
            pastryChef2.DisplayInfo();
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
    }

