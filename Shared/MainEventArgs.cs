using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class MainEventArgs : EventArgs
    {
        public List<EmployeeViewDTO> Employees {  get;}
        /// <summary>
        /// Конструктор для передачи информации из модели
        /// </summary>
        /// <param name="employees"></param>
        public MainEventArgs(List<EmployeeViewDTO> employees)
        {
            Employees = employees;
        }
    }
}
