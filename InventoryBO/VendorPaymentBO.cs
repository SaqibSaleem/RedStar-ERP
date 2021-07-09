using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class VendorPaymentBO
    {
        public int Id { set; get; }
        public int PurchaseOrderId { set; get; }
        public string PurchaseOrderNo { set; get; }
        public int VendorId { set; get; }
        public string VendorName { set; get; }
        public int PaymentTypeId { set; get; }
        public string PaymentTypeName { set; get; }
        public int BankId { set; get; }
        public string BankName { set; get; }
        public string BankBranch { set; get; }
        public string ChkNo { set; get; }
        public DateTime ChkDate { set; get; }
        public DateTime ChkCashDate { set; get; }
        public DateTime PaymentDate { set; get; }
        public double Amount { set; get; }
        public string PaymentNote { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string sPaymentDate { set; get; }
    }
}