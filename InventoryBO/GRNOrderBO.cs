using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class GRNOrderBO
    {
        public int Id { set; get; }
        public DateTime? OrderDate { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string BillNo { get; set; }
        public int DiscountId { get; set; }
        public string DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal OrderTotal { get; set; }
        public decimal DiscountTotal { get; set; }
        public decimal SalesTax { get; set; }
        public decimal FurtherTax { get; set; }
        public decimal NetAmount { get; set; }
        public int YearNo { get; set; }
        public int MonthNo { get; set; }
        public int FinancialYearId { get; set; }
        public int FinanicialYearNo { get; set; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public int PurchaseOrderId { set; get; }
        public string PurchaseOrderNo { set; get; }
        public DateTime PurchaseOrderDate { set; get; }
        public string ReferenceNo { set; get; }
        public string Note { set; get; }
        public string ModeOfPayment { set; get; }
        public int DemandNoteId { get; set; }
        public string DemandNoteNo { get; set; }

        public int WareHoueId { get; set; }
        public string WareHouseName { get; set; }
        public int IsReturn { set; get; }
        public int CustomerId { set; get; }
        public string CustomerName { set; get; }
        public int OrderStatus { set; get; }
    }
}