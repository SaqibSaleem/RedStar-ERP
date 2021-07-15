using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class VendorAllLeadgerBO
    {
        public int VendorId { set; get; }
        public int ChartOfAccountId { set; get; }
        public string ChartOfAccountName { set; get; }
        public string VendorCode { set; get; }
        public string VendorName { set; get; }
        public string PhoneNumber { set; get; }
        public double OpeningBalance { set; get; }
        public double Debit { set; get; }
        public double Credit { set; get; }
        public double ClosingBalance { set; get; }
        public int YearNo { set; get; }
        public int MonthNo { set; get; }

    }
}