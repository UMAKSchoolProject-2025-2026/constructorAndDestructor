using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace constructorAndDestructor
{
    class Car
    {
        //Fields
        private string Make;
        private string Model;
        private int Year;

        //Constructor
        public Car(string make, string model, int year)
        {
            Make = make;
            Model = model;
            Year = year;
            Console.WriteLine("Car object created");
        }

        public Car(string make, string model)
        {
            Make = make;
            Model = model;
            Year = 0;
            Console.WriteLine("Car object created without year");
        }

        public Car()
        {
            Make = "Unknown";
            Model = "Unknown";
            Year = 0;
            Console.WriteLine("Car object created with default parameters");
        }

        //Destructor

        ~Car()
        {
            Console.WriteLine("Car object destroyed");
        }

        //Display method
        public void DisplayInfo()
        {
            Console.WriteLine($"Make: {Make}, Model: {Model}, Year: {Year}");
        }
    }
}
