using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class VendorledgerBO
    {
        public List<LedgerVendor> cLedgerVendor { set; get; }
        public List<VendorrLedgerEntries> cVendorrLedgerEntries { set; get; }
        public List<VendorMaster> cVendorMaster { set; get; }
    }
    public class LedgerVendor
    {
        public double OpeningBalance { get; set; }
        public int MonthNo { get; set; }
        public int YearNo { get; set; }
    }
    public class VendorrLedgerEntries
    {
        public int Id { get; set; }
        public int CustomerInvoiceId { get; set; }
        public double PaidAmount { get; set; }
        public double OrderAmount { get; set; }
        public double Balance { get; set; }
        public string PaymentType { get; set; }
        public string BankTransactionNo { get; set; }
        public string ChequeNo { get; set; }
        public DateTime ChequeDate { get; set; }
        public DateTime ChequeWithDrawDate { get; set; }
        public DateTime BookingDate { get; set; }
        public string Notes { get; set; }
        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public string DocNo { get; set; }
        public string Description { get; set; }
        public string VType { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public int CustomerId { get; set; }
        public int VendorId { get; set; }
        public int MonthNo { get; set; }
        public int YearNo { get; set; }
        public string GRNBillNo { set; get; }
        public string PaymentRecieptNo { set; get; }
        public string GRNDescription { set; get; }
    }
    public class VendorMaster
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string EmailAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string OpeningBalance { get; set; }
        public string CustomerTypeName { get; set; }
        public string CreditLimit { get; set; }
        public string CustomerCode { get; set; }
    }
}