namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
          NepaliTeacher np= new NepaliTeacher();
            np.Name ="ashish";
            Console.WriteLine("Name:" +np.Name);
            np.Teaching();
            np.SalaryInfo();

            Console.WriteLine("---------------------");
            EnglishTeacher en = new EnglishTeacher();
            en.Name = "john";
            Console.WriteLine("Name:" + en.Name);
            en.Teaching();
            en.SalaryInfo();
        }
    }
}
