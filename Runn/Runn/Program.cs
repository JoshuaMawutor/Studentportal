using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeReference;

namespace Runn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager Manager = new StudentManager();
            Console.WriteLine("Enter 1 => Add Student, 2 => Display Result, other => Quit: ");
            string recieve = Console.ReadLine();

            switch (recieve)
            {
                case "1":
                    Manager.addStudent();
                    break;
                case "2":
                    Manager.addStudent();
                    Manager.DisplayResult();
                    break;
                default:
                    Console.WriteLine("Invalid Input");
                    break;
            }
            Console.ReadKey();

        }
    }
}
