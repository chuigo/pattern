using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class DegreeEventArgs: EventArgs
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public string Area { get; set; }
        /// <summary>
        /// Конструктор для передачи данных о ученой степени
        /// </summary>
        /// <param name="title">название</param>
        /// <param name="year">год</param>
        /// <param name="area">сфера</param>
        public DegreeEventArgs(string title, int year, string area)
        {
            Title = title;
            Year = year;
            Area = area;
        }
    }
}
