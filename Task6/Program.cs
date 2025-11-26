namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop = new Laptop("Dell",  999);
            Smartphone smartphone = new Smartphone("Samsung Galaxy note 25 ultra", 200);

            store.AddDevice(laptop);
            store.AddDevice(smartphone);

            // Display all device details in the store
            Console.WriteLine("\n All Device Details:\n");
            store.ShowAllDeviceDetails();

        }
    }
}