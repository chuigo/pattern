using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class BankEventArgs : EventArgs
    {
        public string BankName {  get; set; }
        public BankEventArgs(string bankName)
        {
            BankName = bankName;
        }
    }
}
