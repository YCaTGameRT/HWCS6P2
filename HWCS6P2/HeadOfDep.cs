using HWCS6P1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS6P2 {
    class HeadOfDep : ISalary, IConsoleOut {
        private string _name;
        private int _workDays;

        public string FullName {
            set {
                _name = value;
            }
            get {
                return _name;
            }
        }
        public int WorkDays {
            set {
                _workDays = value;
            }
            get {
                return _workDays;
            }
        }

        public double CalculateSalary() {
            return _workDays * 2500;
        }

        public void Print() {
            Console.Write($"ФИО: {FullName}\nЗарплата: {WorkDays}\nНалог: {Accounting.Tax(this, this.WorkDays)}\n");
        }
    }
}
