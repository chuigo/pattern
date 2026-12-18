using System;
using System.Collections.Generic;
using System.Text;

namespace pattern
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public IBankService BankService { get; set; }

        public Employee(string name, double baseSalary, IBankService bankService)
        {
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
        }

        public abstract string GetInfo();
        public virtual double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
        public virtual void SetBankService(IBankService bankService)
        {
            BankService = bankService;
        }
    }
}
