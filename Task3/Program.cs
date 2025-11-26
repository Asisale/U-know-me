namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Printer p = new Printer();
            p.Print("Hello, World!");
            p.Print(42);
            p.print("Repeat this message", 5);
        }
    }
}
