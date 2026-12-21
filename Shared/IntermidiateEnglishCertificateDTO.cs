using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer
{
    public class IntermidiateEnglishCertificateDTO : IDomainObject
    {
        public int ID {  get; set; }
        public int EmployeeID { get; set; }
        public string ExaminationTitle { get; set; }
        public int YearOfCertificate { get; set; }
    }
}
