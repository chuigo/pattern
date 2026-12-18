using System;
using System.Collections.Generic;
using System.Text;

namespace pattern
{
    public class AcademicDegree : EmployeeDecorator
    {
        public string DissertationTitle { get; set; }
        public int Year { get; set; }
        public string ScienceArea { get; set; }

        public AcademicDegree(Employee employee, string dissertationtitle , int year, string sciencearea) : base(employee)
        {
            DissertationTitle = dissertationtitle;
            Year = year;
            ScienceArea = sciencearea;
        }
        public override string GetInfo()
        {
            return $"{employee.GetInfo()}, с ученой степенью в {ScienceArea}. Диссертация: {DissertationTitle}, {Year} года";
        }
    }
}
