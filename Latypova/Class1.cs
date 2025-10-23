using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Latypova
{
    abstract class Chef
    {
        private string name;
        private int age;
        private int experience;
        private string specialty;
        public Chef(string name, int age, int experience, string specialty)
        {
            this.name = name;
            this.age = age;
            this.experience = experience;
            this.specialty = specialty;
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set
            {
                if (value > 0 && value < 100)
                    age = value;
            }
        }
        public int Experience
        {
            get { return experience; }
            set
            {
                if (value >= 0)
                    experience = value;
            }
        }
        public string Specialty
        {
            get { return specialty; }
        }
        public void DisplayInfo()
        {
            Console.WriteLine("Информация о поваре");
            Console.WriteLine("Имя: " + name);
            Console.WriteLine("Возраст: " + age);
            Console.WriteLine("Опыт работы: " + experience + " лет");
            Console.WriteLine("Специализация: " + specialty);
        }
        public void CookDish(string dish)
        {
            Console.WriteLine(name + " готовит " + dish + "!");
        }
        public void AttendCookingClass(string className)
        {
            Console.WriteLine(name + " посещает кулинарный класс: " + className);
            experience++;
        }
        public virtual void IntroduceYourself()
        {
            Console.WriteLine("Здравствуйте! Меня зовут " + name + ", я повар.");
        }
        public void TakeBreak()
        {
            Console.WriteLine(name + " делает перерыв на отдых.");
        }
        public abstract void PrepareSpecialDish();
    }
    class HeadChef : Chef
    {
        private int teamSize;
        private string restaurantName;
        public HeadChef(string name, int age, int experience, string specialty, int teamSize, string restaurantName)
            : base(name, age, experience, specialty)
        {
            this.teamSize = teamSize;
            this.restaurantName = restaurantName;
        }
        public HeadChef(string name, int age, string specialty)
            : base(name, age, 5, specialty)
        {
            this.teamSize = 3;
            this.restaurantName = "Ресторан без названия";
        }
        public int TeamSize
        {
            get { return teamSize; }
            set
            {
                if (value > 0)
                    teamSize = value;
            }
        }
        public string RestaurantName
        {
            get { return restaurantName; }
        }
        public override void IntroduceYourself()
        {
            Console.WriteLine("Добрый день! Я " + Name + ", шеф-повар ресторана '" + restaurantName + "'.");
        }
        public override void PrepareSpecialDish()
        {
            Console.WriteLine(Name + " готовит авторское блюдо высокой кухни!");
            Console.WriteLine("Блюдо подается с особой презентацией.");
        }
        public void ManageTeam()
        {
            Console.WriteLine(Name + " руководит командой из " + teamSize + " поваров.");
        }
        public void CreateMenu()
        {
            Console.WriteLine(Name + " разрабатывает новое меню для ресторана '" + restaurantName + "'.");
        }
        public void CheckQuality()
        {
            Console.WriteLine(Name + " проверяет качество всех приготовленных блюд.");
        }
        public void HireEmployee(string employeeName)
        {
            Console.WriteLine(Name + " нанимает нового сотрудника: " + employeeName);
            teamSize++;
        }
        public void ConductMeeting()
        {
            Console.WriteLine(Name + " проводит планерку с командой перед началом рабочего дня.");
        }
    }
    class SousChef : Chef
    {
        private string assistantTo;
        private bool canReplaceHead;
        public SousChef(string name, int age, int experience, string specialty, string assistantTo, bool canReplaceHead)
            : base(name, age, experience, specialty)
        {
            this.assistantTo = assistantTo;
            this.canReplaceHead = canReplaceHead;
        }
        public SousChef(string name, int age, string specialty)
            : base(name, age, 2, specialty)
        {
            this.assistantTo = "Главный шеф";
            this.canReplaceHead = false;
        }
        public string AssistantTo
        {
            get { return assistantTo; }
            set { assistantTo = value; }
        }
        public bool CanReplaceHead
        {
            get { return canReplaceHead; }
            set { canReplaceHead = value; }
        }
        public override void IntroduceYourself()
        {
            Console.WriteLine("Привет! Я " + Name + ", су-шеф, помощник " + assistantTo + ".");
        }
        public override void PrepareSpecialDish()
        {
            Console.WriteLine(Name + " готовит фирменное блюдо по рецепту шефа!");
            if (canReplaceHead)
                Console.WriteLine("Может заменить главного шефа при необходимости.");
        }
        public void HelpHeadChef()
        {
            Console.WriteLine(Name + " помогает главному шефу " + assistantTo + " в подготовке блюд.");
        }
        public void TrainJuniors()
        {
            Console.WriteLine(Name + " обучает младших поваров правильной технике приготовления.");
        }
        public void ManageKitchen()
        {
            Console.WriteLine(Name + " следит за порядком и чистотой на кухне.");
        }
        public void CheckIngredients()
        {
            Console.WriteLine(Name + " проверяет наличие и качество ингредиентов на складе.");
        }
        public void CoordinateWork()
        {
            Console.WriteLine(Name + " координирует работу кухонного персонала во время смены.");
        }
    }
    class PastryChef : Chef
    {
        private string favoriteDessert;
        private int dessertsCreated;
        public PastryChef(string name, int age, int experience, string specialty, string favoriteDessert, int dessertsCreated)
            : base(name, age, experience, specialty)
        {
            this.favoriteDessert = favoriteDessert;
            this.dessertsCreated = dessertsCreated;
        }
        public PastryChef(string name, int age)
            : base(name, age, 1, "Кондитерское дело")
        {
            this.favoriteDessert = "Шоколадный торт";
            this.dessertsCreated = 0;
        }
        public string FavoriteDessert
        {
            get { return favoriteDessert; }
            set { favoriteDessert = value; }
        }
        public int DessertsCreated
        {
            get { return dessertsCreated; }
        }
        public override void IntroduceYourself()
        {
            Console.WriteLine("Здравствуйте! Я " + Name + ", кондитер. Мой любимый десерт: " + favoriteDessert + ".");
        }
        public override void PrepareSpecialDish()
        {
            Console.WriteLine(Name + " создает изысканный десерт: " + favoriteDessert + "!");
            dessertsCreated++;
            Console.WriteLine("Всего создано десертов: " + dessertsCreated);
        }
        public void DecorateDesert()
        {
            Console.WriteLine(Name + " украшает десерт кремовыми розочками и свежими фруктами.");
        }
        public void BakePastry()
        {
            Console.WriteLine(Name + " выпекает ароматную свежую выпечку в духовке.");
        }
        public void MakeDough()
        {
            Console.WriteLine(Name + " замешивает воздушное тесто для десерта.");
        }
        public void PrepareFrosting()
        {
            Console.WriteLine(Name + " готовит нежный крем для украшения торта.");
        }
        public void CreateWeddingCake(int tiers)
        {
            Console.WriteLine(Name + " создает свадебный торт из " + tiers + " ярусов!");
            dessertsCreated++;
        }
    }
}