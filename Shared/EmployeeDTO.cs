using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer
{
    public class EmployeeDTO : IDomainObject
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public string Profession {  get; set; }
        public string BankName { get; set; }
    }
}
