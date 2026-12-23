using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class CertificateEventArgs: EventArgs
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public CertificateEventArgs(string title, int year)
        {
            Title = title;
            Year = year;
        }
    }
}
