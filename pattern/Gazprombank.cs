using System;
using System.Collections.Generic;
using System.Text;

namespace pattern
{
    public class Gazprombank : IBankService
    {
        public string Name => "Газпромбанк";
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * 0.985;
        }
    }
}
