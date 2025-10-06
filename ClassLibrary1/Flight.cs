using System;
using System.Collections.Generic;
using System.Text;

namespace FlightClasses
{
 
    
        public class Receipts
        {
            public string NameFile { get; set; }
            public DateTime Date { get; set; }
            public int QuantityMoney { get; set; }
            public string Currency { get; set; }

            public Receipts(string NameFile, DateTime Date, int QuantityMoney, string Currency)
            {
                this.NameFile = NameFile;
                this.Date = Date;
                this.QuantityMoney = QuantityMoney;
                this.Currency = Currency;
            }
        }
        public class Actions
        {
            public string ActionName { get; set; }
            public int QuantityMoney { get; set; }
            public string Currency { get; set; }

            public Actions(string ActionName, int QuantityMoney, string Currency)
            {
                this.ActionName = ActionName;
                this.QuantityMoney = QuantityMoney;
                this.Currency = Currency;
            }
        }
    }

