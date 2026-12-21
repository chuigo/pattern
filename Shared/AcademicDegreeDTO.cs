using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer
{
    public class AcademicDegreeDTO : IDomainObject
    {
        public int ID { get; set; }
        public int EmployeeID { get; set; }
        public string DissertationTitle { get; set; }
        public int Year { get; set; }
        public string ScienceArea { get; set; }
    }
}
