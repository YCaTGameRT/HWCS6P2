using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS6P2 {
    class Accounting {
        public static double Tax(ISalary obj, int days) {
            return obj.CalculateSalary() * 13 / 100;
        }
    }
}
