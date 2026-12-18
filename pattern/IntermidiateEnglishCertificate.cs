using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace pattern
{
    public class IntermidiateEnglishCertificate : EmployeeDecorator
    {
        public string ExaminationTitle { get; set; }
        public int YearOfCertificate { get; set; }

        public IntermidiateEnglishCertificate(Employee employee, string  examinationTitle, int yearOfCertificate) : base(employee)
        {
            ExaminationTitle = examinationTitle;
            YearOfCertificate = yearOfCertificate;
        }

        public override string GetInfo()
        {
            return $"{employee.GetInfo()}, с английским уровня Intermidiate: сертификат {ExaminationTitle}, {YearOfCertificate} года";
        }
    }
}
