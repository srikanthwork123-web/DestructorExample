using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DestructorExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee C = new Employee();
            C.GetEmployee(2, 3);
            C.DisplayValue();
            Console.ReadLine();
        }
    }
}
