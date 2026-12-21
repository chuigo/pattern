using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Scientist : Employee
    {
        public Scientist(int id, string  name, double baseSalary, IBankService bankService) : base(id, name, baseSalary, bankService)
        {
        }
        public override string GetInfo()
        {
            return "Ученый";
        }
    }
}
