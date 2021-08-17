using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class CustomerledgerBO
    {
        public List<LedgerCustomer> cLedgerCustomer { set; get; }
        public List<CustomerLedgerEntries> cCustomerLedgerEntries { set; get; }
        public List<CustomerMaster> cCustomerMaster { set; get; }
    }
    public class LedgerCustomer
    {
        public double OpeningBalance { get; set; }
        public int MonthNo { get; set; }
        public int YearNo { get; set; }
    }
    public class CustomerLedgerEntries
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
        public int MonthNo { get; set; }
        public int YearNo { get; set; }
        public int SaleOrderId { set; get; }
        public int GatePassId { set; get; }
        public string VoucherDescription { set; get; }
    }
    public class CustomerMaster
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string MobileNo { get; set; }
        public string EmailAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string OpeningBalance { get; set; }
        public string CustomerTypeName { get; set; }
        public string CreditLimit { get; set; }
        public string CustomerCode { get; set; }
    }
}