using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class CustomerInvoiceBO
    {
        public List<CustomerInvoiceMaster> cCustomerInvoiceMaster { set; get; }
        public List<CustomerInvoiceMasterDetail> cCustomerInvoiceMasterDetail { set; get; }


    }
    public class CustomerInvoiceMaster
    {
        public int Id { set; get; }
        public int CustomerId { set; get; }
        public string CustomerName { set; get; }
        public int SaleOrderId { set; get; }
        public string SaleOrderNo { set; get; }
        public DateTime InvoiceDate { set; get; }
        public double GrossAmount { set; get; }
        public double SaleTax { set; get; }
        public double TaxRate { set; get; }
        public double NetAmountWithoutTax { set; get; }
        public double NetAmount { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifedDate { set; get; }
        public string Note { set; get; }
        public string DiscountType { set; get; }
        public int DiscountPerFlat { set; get; }
        public double DiscountValue { set; get; }
        public int GatePassId { set; get; }
        public string GatePassNo { set; get; }
        public DateTime SaleOrderDate { set; get; }
        public DateTime GatePassDate { set; get; }
        public string sStatus { get; set; }
        public DateTime BookingDate { set; get; }
        public double ItemDiscountValue { set; get; }
        public double ItemNetAmount { set; get; }
       public string sInvoiceDate { set; get; }
    }
    public class CustomerInvoiceMasterDetail
    {
        public Int64 Id { set; get; }
        public int CustomerIvoiceId { set; get; }
        public int ItemId { set; get; }
        public string ItemName { set; get; }
        public double SalePrice { set; get; }
        public double TaxValue { set; get; }
        public double TaxRate { set; get; }
        public double PurchasePrice { set; get; }
        public int BrandId { set;get; }
        public string BrnadName { set; get; }
        public int CategoryId { set; get; }
        public string CategoryName { set; get; }
        public int ItemTypeId { set; get; }
        public string ItemTypeName { set; get; }
        public int UnitId { set; get; }
        public string UnitName { set; get; }
        public int DiscountId { set; get; }
        public string DiscountType { set; get; }
        public double DiscountValue { set; get; }
        public int DiscPerFlat { set; get; }
        public double TotalAmount { set; get; }
        public double NetAmount { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public object Quantity { set; get; }

    }
}