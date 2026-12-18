using System;
using System.Collections.Generic;
using System.Text;

namespace pattern
{
    public class Sberbank : IBankService
    {
        public string Name => "Сбербанк";
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * 0.99;
        }
    }
}
