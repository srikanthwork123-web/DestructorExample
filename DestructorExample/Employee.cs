using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DestructorExample
{
    internal class Employee
    {
        int empnumber, empName;//created 2 variables of int type.
        public void GetEmployee(int eno, int ename)
        {
            empnumber = eno;
            empName = ename;
        }
        public void DisplayValue()
        {//Without this keyword also we can access the non static variables inside the class.
            Console.WriteLine("empnumber is = " + empnumber);
            Console.WriteLine("empName is= " + empName);
        }
        //A destructor works opposite to constructor,C# destructor cannot have parameters and AccessModifiers.
        //~  this symbol  is called Tilt.it is aviable in your keyboard above Tab button.
        ~Employee()//Destructor destroy the object when the instance is no longer required.
        {
            //It is used to destroy object after using the object successfully.To remove the memory of the object frommheap.
        }
    }
}
