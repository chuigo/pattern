using System;
using System.Collections.Generic;
using System.Text;

namespace pattern
{
    public class Manager : Employee
    {
        public Manager(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService)
        {
        }
        public override string GetInfo()
        {
            return "Менеджер";
        }
    }
}
