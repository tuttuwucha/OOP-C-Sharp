using System;

namespace ConsoleApp
{
    abstract class Vehicle
    {
        protected string brand;
        public string Brand
        {
            get {return brand;}
        }
        protected string model{ get; set; }
        public string Model
        {
            get {return model;}
        }
        protected int year{ get; set; }
        public int Year
        {
            get {return year;}
        }
        public Vehicle(string Brand, string Model, int Year) {
            brand = Brand;
            model = Model;
            year = Year;
        }

        public abstract void StartEngine();
        
        public virtual string GetInfo()
        {
            return $"Brand: {brand}\nModel: {model}\nYear: {year}";
        }
    } 

}