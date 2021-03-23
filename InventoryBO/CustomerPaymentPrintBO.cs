using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class CustomerPaymentPrintBO
    {
        public int Id { get; set; }
        public string CustomerInvoiceNo { get; set; }
        public string CustomerName { get; set; }
        public string PaymentTypeName { get; set; }
        public string BankName { get; set; }
        public DateTime PaymentDate { get; set; }
        public double Amount { get; set; }
    }
}