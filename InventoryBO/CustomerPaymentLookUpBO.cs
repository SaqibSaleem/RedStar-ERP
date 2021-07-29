using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class CustomerPaymentLookUpBO
    {
        public List<CustomerInvoice> cCustomerInvoice { set; get; }
        public List<Customer> cCustomer { set; get; }
        public List<PaymentType> cPaymentType { set; get; }
        public List<Bank> cBank { set; get; }
        public List<CustomerPaymentComputerNo> cCustomerPaymentComputerNo { set; get; }
        public List<AccountManagerBO> cAccountManagerBO { set; get; }
    }
    public class CustomerInvoice
    {
        public int Id { get; set; }
        public string SaleOrderNo { get; set; }
    }
    public class Customer
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
    }
    public class PaymentType
    {
        public int Id { get; set; }
        public string PaymentTypeName { get; set; }
    }
    public class Bank
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class CustomerPaymentComputerNo
    {
        public int ComputerNo { get; set; }
        
    }
}