using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class BankEventArgs : EventArgs
    {
        public string BankName {  get; set; }
        /// <summary>
        /// конструктор для передачи данных о названии банка
        /// </summary>
        /// <param name="bankName">название банка</param>
        public BankEventArgs(string bankName)
        {
            BankName = bankName;
        }
    }
}
