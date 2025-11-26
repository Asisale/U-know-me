namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
         Car car = new Car();
            car.Display();
            car.StartEnine();
            car.StopEngine();

            Console.WriteLine("-------------------");
            
            Bike bike = new Bike();
            bike.Display();
            bike.StartEnine();
            bike.StopEngine();
        }
    }
}
