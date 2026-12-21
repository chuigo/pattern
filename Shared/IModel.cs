using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public interface IModel
    {
        public event Action<MainEventArgs> DataChanged;
        public List<EmployeeViewDTO> GetAllEmployees();
        public void ChangeBank(int employeeId, string bankName);
        public void AddEmployee(string name, double baseSalary, string profession, string bankName);
        public void AddAcademicDegree(int employeeId, string title, int year, string area);
        public void AddCertificate(int employeeId, string title, int year);
    }
}
