using System;
using System.Collections.Generic;
using System.Text;

namespace pattern
{
    public interface IBankService
    {
        string Name { get; }
        double CalculateSalary(double baseSalary);
    }
}
