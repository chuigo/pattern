using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public abstract class EmployeeDecorator : Employee
    {
        protected Employee employee;
        public EmployeeDecorator(Employee employee) : base(employee.ID, employee.Name, employee.BaseSalary, employee.BankService)
        {
            this.employee = employee;
        }

        public override string GetInfo()
        {
            return employee.GetInfo();
        }

        public override double CalculateSalary()
        {
            return employee.CalculateSalary();
        }
        public override void SetBankService(IBankService bankService)
        {
            employee.SetBankService(bankService);
            base.SetBankService(bankService);
        }
    }
}
