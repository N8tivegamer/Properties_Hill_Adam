using System.Runtime.CompilerServices;

namespace Properties_Hill_Adam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a new Car object and set its properties
            Car car = new Car();
            car.Make = "Porsche";
            car.Model = "Taycan";

            // Display the details of the first car
            Console.WriteLine($"Make: {car.Make}, Model: {car.Model}");

            // Create another Car object and set its properties
            Car car2 = new Car();
            car2.Make = "Toyota GR" ;
            car2.Model = "Supra";

            // Display the details of the second car
            Console.WriteLine($"Make: {car2.Make}, Model: {car2.Model}");

            // Create a third Car object and set its properties
            Car car3 = new Car();
            car3.Make = "Ford F-150";
            car3.Model = "SVT Raptor";

            // Display the details of the third car
            Console.WriteLine($"Make: {car3.Make}, model: {car3}");
        }
    }
}
