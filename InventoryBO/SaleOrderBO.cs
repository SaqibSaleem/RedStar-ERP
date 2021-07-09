using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class SaleOrderBO
    {

        public int Id { set; get; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime SaleOrderDate { get; set; }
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
        public List<SaleOrderDetail> saleorderdetail { set; get; }
        public string Note { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public string LocalExport { get; set; }
        public int IsReturn { set; get; }
        public int IsTaxable { set; get; }
        public int SaleOrderStatus { set; get; }
        public string sSaleOrderDate { get; set; }
    }
    public class CustomerDiscuountBO
    {
        public int Id { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public string BarCode { get; set; }
        public string Picture { set; get; }
        public double SalePrice { get; set; }
        public double TaxValue { get; set; }
        public double PurchasePrice { get; set; }
        public double NetPrice { get; set; }
        public double TaxRate { get; set; }
        public double DiscountValue { set; get; }
        public double MinStockValue { get; set; }
    }
}