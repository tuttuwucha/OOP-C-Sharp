using System;

namespace ConsoleApp
{
    class Student
    {
        public string Name;

        //protected чтобы дети этого класса тоже могли ее трогать
        protected int Grade;
        
        //private потому что нефиг кому либо трогать такое
        private bool Mobilizovan;

        //public чтобы можно было использовать везде чтобы узнать информацию
        public void DisplayInfo()
        {
            TryMobilizovat();
            Console.WriteLine($"Name: {Name}\nGrade: {Grade}\nMobilizovan: {Mobilizovan}");
        }

        //internal чтобы дети этого класса тоже могли себя мобилизовать
        internal void TryMobilizovat()
        {
            if(Grade <= 2)
            {
                Mobilizovan = true;
            }
        }
    }
}