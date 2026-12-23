using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class MainEventArgs : EventArgs
    {
        public List<EmployeeViewDTO> Employees {  get;}
        public MainEventArgs(List<EmployeeViewDTO> employees)
        {
            Employees = employees;
        }
    }
}
