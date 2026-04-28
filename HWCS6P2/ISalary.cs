using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS6P2 {
    interface ISalary {
        double CalculateSalary();

        string FullName { set; get; }
        int WorkDays { set; get; }
    }
}
