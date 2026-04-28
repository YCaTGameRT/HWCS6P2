using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS6P2 {
    class Program {
        static void Main(string[] args) {
            Manager man = new Manager();
            man.FullName = "Хтонов Яков Якович";
            man.WorkDays = 100;
            HeadOfDep head = new HeadOfDep();
            head.FullName = "Тебе Шо Надовна";
            head.WorkDays = 300;
            man.Print();
            Console.Write($"{man.CalculateSalary()}\n\n");
            head.Print();
            Console.Write($"{head.CalculateSalary()}\n\n");

            Console.ReadKey();
        }
    }
}
