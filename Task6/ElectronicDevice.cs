using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    public abstract class ElectronicDevice
    {
        private string brand;
        private double price;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
                else
                    throw new ArgumentException("Price must be greater than zero.");
            }
        }
        public ElectronicDevice(string brand, double price)
        {
            this.brand = brand;
            this.price = price;
        }



        public abstract void ShowInfo();

    }

    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price)
        {
        }
        public void TurnOnBattery()
        {
            Console.WriteLine("Laptop battery is turned on.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop Brand: {Brand}, Price: {Price:C}");
        }
    }

    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price)
        {
        }
        public void EnableCamera()
        {
            Console.WriteLine("Smartphone camera enabled.");
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone Brand: {Brand}, Price: {Price:C}");
        }
    }

    public class ElectronicsStore
    {
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"{device.Brand} Device added to the store.");
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
            Console.WriteLine($"{device.Brand} Device removed from the store.");
            else
                Console.WriteLine("not found in store");
        }

        public void ShowAllDeviceDetails()
        {
            foreach (ElectronicDevice device in devices)
            {
                device.ShowInfo();

                if (device is Laptop laptop)
                    laptop.TurnOnBattery();
                else if (device is Smartphone smartphone)
                    smartphone.EnableCamera();

                Console.WriteLine();
            }
        }
    }
}

