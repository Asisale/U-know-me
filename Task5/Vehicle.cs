using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
  public abstract class Vehicle
    {
        public  abstract void StartEnine();
        public abstract void StopEngine();
        public void Display()
        {
            Console.WriteLine("This is a vehicle");
        }
    }

    public class Car : Vehicle
    {
        public override void StartEnine()
        {
            Console.WriteLine("Car engine started");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Car engine stopped");
        }
    }

    public class  Bike: Vehicle
    {
        public override void StartEnine()
        {
            Console.WriteLine("Bike engine started");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped");
        }
    }
}
