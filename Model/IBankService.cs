using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public interface IBankService
    {
        string Name { get; }
        double CalculateSalary(double baseSalary);
    }
}
