using System;

namespace ConsoleApp
{
    class Car : Vehicle, IDrivable
    {
        protected int numberOfDoors;
        public int NumberOfDoors
        {
            get {return numberOfDoors;}
        }
        public Car(string Brand, string Model, int Year, int nDoors) : base(Brand, Model, Year)
        {
            numberOfDoors = nDoors;
        }

        public override void StartEngine()
        {
            Console.WriteLine("Двигатель автомобиля заведён");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $"\nNumber of doors: {numberOfDoors}";
        }
        
        public void Drive()
        {
            Console.WriteLine("Ты жоско гонишь на машине");
        }
    } 

}