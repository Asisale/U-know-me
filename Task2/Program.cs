
namespace Task2
{
 
    internal class Program
    {
        static void Main(string[] args)
        {
          
            Car car = new Car();
            car.Brand = "MClaren";
            car.Speed = 150;
            car.Seats = 2;

            car.Start();          
            car.DisplayInfo();     
            car.Stop();           

            Console.WriteLine();

            
            Motorcycle bike = new Motorcycle();
            bike.Brand = "BMW";
            bike.Speed = 120;
            bike.salary = 10000;

            bike.Start();          
            bike.DisplayInfo();    
            bike.Stop();          
        }
    }
}
