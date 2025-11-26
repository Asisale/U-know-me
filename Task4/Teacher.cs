using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    public class Teacher
    {
        public string Name { get; set; }

        public virtual void Teaching()
        {
                       Console.WriteLine("Teacher teacher in English");
        }

        public void SalaryInfo()
        {
            Console.WriteLine("Teacher salary is provided  by school/clg");
        }
    }

    public class  NepaliTeacher: Teacher
    {
        public override void Teaching()
            {
            Console.WriteLine("Nepali Teacher teaching in Nepali");
        }
    }

    public class  EnglishTeacher: Teacher 
    {
        
    }
}
