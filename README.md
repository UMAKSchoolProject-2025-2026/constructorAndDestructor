Followed the instructions for the activity and made a car class with method overloading

<img width="1920" height="1033" alt="{A60273EA-5359-4D3C-B840-9D4A17EA3C9B}" src="https://github.com/user-attachments/assets/4f68f07d-149c-4a74-8133-fdbf85383a81" />

Code:
```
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

```

Then made a main method to call the objects

<img width="1917" height="1024" alt="{D410D8BF-20C5-40C1-98CD-8A30F2AB5C5F}" src="https://github.com/user-attachments/assets/3ea9cb0d-a112-444f-b718-e6359d1eb99a" />


Code:
```
namespace constructorAndDestructor
{   
    class Program
    {
        static void Main()
        {
            Car car1 = new Car("Honda", "Civic", 2022);
            car1.DisplayInfo();

            Car car2 = new Car("Toyota", "Corolla");
            car2.DisplayInfo();

            Car car3 = new Car();
            car3.DisplayInfo();

            Console.WriteLine("End of Program");
        }
    }
} 
```

A notable mention is that the destructor runs when the garbage collector deletes an object, not when the program ends. So even if you wait, it might not show up because the program usually closes before the garbage collector does its thing. It’s not about time, it’s just that the cleanup never happens before the app shuts down.


