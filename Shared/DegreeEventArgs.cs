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
        public DegreeEventArgs(string title, int year, string area)
        {
            Title = title;
            Year = year;
            Area = area;
        }
    }
}
