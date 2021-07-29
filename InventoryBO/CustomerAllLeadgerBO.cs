using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class CustomerAllLeadgerBO
    {
        public int CustomerId { set; get; }
        public int ChartOfAccountId { set; get; }
        public string ChartOfAccountName { set; get; }
        public string CustomerCode { set; get; }
        public string CustomerName { set; get; }
        public string PhoneNumber { set; get; }
        public double OpeningBalance { set; get; }
        public double Debit { set; get; }
        public double Credit { set; get; }
        public double ClosingBalance { set; get; }
        public int YearNo { set; get; }
        public int MonthNo { set; get; }
        public string KeyAccountManager { set; get; }
    }
}