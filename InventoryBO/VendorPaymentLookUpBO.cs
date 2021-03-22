using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class VendorPaymentLookUpBO
    {
        public List<VendorInvoice> cVendorInvoice { set; get; }
        public List<Vendor> cVendor { set; get; }
        public List<VendorPaymentType> cVendorPaymentType { set; get; }
        public List<VendorBank> cVendorBank { set; get; }
    }
    public class VendorInvoice
    {
        public int Id { get; set; }
        public string PurchaseOrderNo { get; set; }
    }
    public class Vendor
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class VendorPaymentType
    {
        public int Id { get; set; }
        public string PaymentTypeName { get; set; }
    }
    public class VendorBank
    {
        public int Id { get; set; }
        public string BankName { get; set; }
    }
}