using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class VendorPaymentPrintBO
    {
        public int Id { get; set; }
        public string PurchaseOrderNo { get; set; }
        public string VendorName { get; set; }
        public string PaymentTypeName { get; set; }
        public string BankName { get; set; }
        public DateTime PaymentDate { get; set; }
        public double Amount { get; set; }
        
    }
}