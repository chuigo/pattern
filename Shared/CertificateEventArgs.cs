using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class CertificateEventArgs: EventArgs
    {
        public string Title { get; set; }
        public int Year { get; set; }
        /// <summary>
        /// Конструктор для передачи данных о сертификате
        /// </summary>
        /// <param name="title">название</param>
        /// <param name="year">год</param>
        public CertificateEventArgs(string title, int year)
        {
            Title = title;
            Year = year;
        }
    }
}
