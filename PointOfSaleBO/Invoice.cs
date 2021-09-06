using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PointOfSaleBO
{
    public class Invoice
    {
        public string InvoiceNumber { set; get; }
        public int POSID { set; get; }
        public string USIN { set; get; }
        public string RefUSIN { set; get; }
        public DateTime DateTime { set; get;}
        public string BuyerName { set; get;}
        public string BuyerNTN { set; get; }
        public string BuyerCNIC { set; get; }
        public string BuyerPhoneNumber { set; get; }
        public double TotalQuantity { set; get; }
        public double TotalSaleValue { set; get; }
        public double TotalTaxCharged { set; get; }
        public double Discount { set; get; }
        public double FurtherTax { set; get; }
        public double TotalBillAmount { set; get; }
        public int PaymentMode { set; get; }
        public int InvoiceType { set; get; }
        public List<InvoiceItems> Items { set; get; }

    }
    public class InvoiceItems
    {
        public string ItemCode { set; get; }
        public string ItemName { set; get; }
        public string PCTCode { set; get; }
        public double Quantity { set; get; }
        public double TaxRate { set; get; }
        public double SaleValue { set; get; }
        public double Discount { set; get; }
        public double FurtherTax { set; get; }
        public double TaxCharged { set; get; }
        public double TotalAmount { set; get; }
        public int InvoiceType { set; get; }
        public string RefUSIN { set; get; }

    }
}