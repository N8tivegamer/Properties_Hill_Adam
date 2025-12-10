using System.Runtime.CompilerServices;

namespace Properties_Hill_Adam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Make = "Porsche";
            car.Model = "Taycan";

            Console.WriteLine($"Make: {car.Make}, Model: {car.Model}");

            Car car2 = new Car();
            car2.Make = "Toyota GR" ;
            car2.Model = "Supra";

            Console.WriteLine($"Make: {car2.Make}, Model: {car2.Model}");

            Car car3 = new Car();
            Console.WriteLine($"Make: {car3.Make}, model: {car3}");
        }
    }
}
