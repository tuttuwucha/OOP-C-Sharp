using System;

namespace ConsoleApp
{
    class Motorcicle : Vehicle, IDrivable
    {
        protected bool hasSidecar;
        public bool HasSidecar
        {
            get {return hasSidecar;}
        }

        public Motorcicle(string Brand, string Model, int Year, bool HasSidecar) : base(Brand, Model, Year)
        {
            hasSidecar = HasSidecar;
        }

        public override void StartEngine()
        {
            Console.WriteLine("Двигатель мотоцикла заведён");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $"\nHas sidecar: {hasSidecar}";
        }

        public void Drive()
        {
            Console.WriteLine("Ты жоско гонишь на мотоцикле");
        }
    } 

}