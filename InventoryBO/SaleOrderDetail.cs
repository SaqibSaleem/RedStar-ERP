using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class SaleOrderDetail
    {
        public Int64 Id { set; get; }
        public int SaleOrderId { set; get; }
        public int ItemId { set; get; }
        public string ItemName { set; get; }
        public double SalePrice { set; get; }
        public double TaxValue { set; get; }
        public double TaxRate { set; get; }
        public double PurchasePrice { set; get; }
        public int BrandId { set; get; }
        public string BrnadName { set; get; }
        public int CategoryId { set; get; }
        public string CategoryName { set; get; }
        public int ItemTypeId { set; get; }
        public  string ItemTypeName { set; get; }
        public int UnitId { set; get; }
        public string UnitName { set; get; }
        public int DiscountId { set; get; }
        public string DiscountType { set; get; }
        public double DiscountValue { set; get; }
        public double DiscPerFlat { set; get; }
        public double TotalAmount { set; get; }
        public double NetAmount { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int Sync { set; get; }
        public double Quantity { set; get; }
        public string ItemCode { set; get; }
        public string BarCode { set; get; }
        public string SaleOrderNo { set; get; }


    }
}