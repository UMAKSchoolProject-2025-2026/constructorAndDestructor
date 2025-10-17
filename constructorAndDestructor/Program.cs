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