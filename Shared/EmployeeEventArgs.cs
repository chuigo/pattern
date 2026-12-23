using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class EmployeeEventArgs : EventArgs
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public string Profession {  get; set; }
        public string BankName { get; set; }
        public EmployeeEventArgs(string name,double basesalary, string profession, string bankname)
        {
            Name = name;
            BaseSalary = basesalary;
            Profession = profession;
            BankName = bankname;
        }
        public EmployeeEventArgs(int id)
        {
            ID = id;
        }
    }
}
