using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public abstract class Employee
    {
        public int ID {  get; set; }
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public IBankService BankService { get; set; }

        public Employee(int id, string name, double baseSalary, IBankService bankService)
        {
            ID = id; 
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
