using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer;
using Shared;

namespace Model
{
    public class Logic : IModel
    {
        public event Action<MainEventArgs> DataChanged;
        private readonly IRepository<EmployeeDTO> _employees;
        private readonly IRepository<AcademicDegreeDTO> _degrees;
        private readonly IRepository<IntermidiateEnglishCertificateDTO> _certificates;

        public Logic(IRepository<EmployeeDTO> employees,IRepository<AcademicDegreeDTO> degrees,IRepository<IntermidiateEnglishCertificateDTO> certificates)
        {
            _employees = employees;
            _degrees = degrees;
            _certificates = certificates;
        }
        public List<EmployeeViewDTO> GetAllEmployees()
        {
            var result = new List<EmployeeViewDTO>();

            var employees = _employees.GetAll().ToList();
            var degreesAll = _degrees.GetAll().ToList();
            var certificatesAll = _certificates.GetAll().ToList();
            foreach (var entity in employees)
            {
                IBankService bank;
                if (entity.BankName == "Сбербанк")
                {
                    bank = new Sberbank();
                }
                else
                {
                    bank = new Gazprombank();
                }
                Employee employee;
                switch (entity.Profession)
                {
                    case "Инженер": employee = new Engineer(entity.ID, entity.Name, entity.BaseSalary, bank); break;
                    case "Менеджер": employee = new Manager(entity.ID, entity.Name, entity.BaseSalary, bank); break;
                    case "Ученый": employee = new Scientist(entity.ID, entity.Name, entity.BaseSalary, bank); break;
                    default: throw new Exception("Неизвестная профессия");
                }
                var degrees = degreesAll.Where(d => d.EmployeeID == entity.ID).ToList();
                foreach (var degree in degrees)
                {
                    employee = new AcademicDegree(employee, degree.DissertationTitle, degree.Year, degree.ScienceArea);
                }

                var certificates = certificatesAll.Where(c => c.EmployeeID == entity.ID).ToList();
                foreach (var certificate in certificates)
                {
                    employee = new IntermidiateEnglishCertificate(employee, certificate.ExaminationTitle, certificate.YearOfCertificate);
                }
                result.Add(MapToDto(employee));
            }
            return result;
        }
        public void ChangeBank(int employeeId, string bankName)
        {
            var entity = _employees.ReadByID(employeeId);
            if (entity == null) throw new Exception($"ID {employeeId} не найден");
            entity.BankName = bankName;
            _employees.Update(entity);
            DataChanged?.Invoke(new MainEventArgs(GetAllEmployees()));
        }
        public void AddEmployee(string name, double baseSalary, string profession, string bankName)
        {
            _employees.Add(new EmployeeDTO
            {
                Name = name,
                BaseSalary = baseSalary,
                Profession = profession,
                BankName = bankName
            });
            DataChanged?.Invoke(new MainEventArgs(GetAllEmployees()));
        }
        public void AddAcademicDegree(int employeeId, string title, int year, string area)
        {
            _degrees.Add(new AcademicDegreeDTO
            {
                EmployeeID = employeeId,
                DissertationTitle = title,
                Year = year,
                ScienceArea = area
            });
            DataChanged?.Invoke(new MainEventArgs(GetAllEmployees()));
        }
        public void AddCertificate(int employeeId, string title, int year)
        {
            _certificates.Add(new IntermidiateEnglishCertificateDTO
            {
                EmployeeID = employeeId,
                ExaminationTitle = title,
                YearOfCertificate = year
            });
            DataChanged?.Invoke(new MainEventArgs(GetAllEmployees()));
        }
        public EmployeeViewDTO MapToDto(Employee employee)
        {
            return new EmployeeViewDTO
            {
                ID = employee.ID,
                Name = employee.Name,
                Salary = employee.CalculateSalary(),
                BankName = employee.BankService.Name,
                Info = employee.GetInfo()
            };
        }
    }
}
