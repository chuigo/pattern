using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Shared
{
    public interface IView
    {
        public event Action<EmployeeEventArgs> AddEmployeeClicked;
        public event Action<CertificateEventArgs> AddCertificateClicked;
        public event Action<DegreeEventArgs> AddDegreeClicked;
        public event Action<BankEventArgs> ChangeBankClicked;
        public event Action<EmployeeEventArgs> IndexListChanged;
        public void UpdateScreen(List<EmployeeViewDTO> employees);
        public void ShowEmployeeInfo(string info);
    }
}
