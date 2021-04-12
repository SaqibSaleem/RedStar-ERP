using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ItemBO
    {
        public int Id { get; set; }
        public string Code { set; get; }
        public string Name { set; get; }
        public string BarCode { get; set; }
        public string Picture { set; get; }
        public double SalePrice { get; set; }
        public double TaxValue { get; set; }
        public double PurchasePrice { get; set; }
        public double NetPrice { get; set; }
        public double TaxRate { get; set; }
        public double MinStockValue { get; set; }
        public int BrandId { set; get; }
        public string BrandName { set; get; }
        public int CategoryId { set; get; }
        public string CategoryName { set; get; }
        public int ItemTypeId { set; get; }
        public string ItemTypeName { set; get; }
        public int AttributeId { set; get; }
        public string AttributeName { set; get; }
        public int Status { set; get; }
        public string sStatus { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifiedBy { set; get; }
        public string Location { get; set; }
        public string RackNo { get; set; }
        public int StoreId { set; get; }
        public string StoreName { set; get; }
        public int UnitId { set; get; }
        public string UnitName { set; get; }
        public double EcomPrice { set; get; }
        public string ItemSlug { set; get; }
      
        public string Description { set; get; }
        public int BranchId { set; get; }
        public int CustomerId { set; get; }
        public int AvailableForECom { set; get; }
        public double PerUnitPrice { set; get; }
        public double QuantityBoxLitre { set; get; }
        public int FeaturedForECom { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public double OpeningBalance { set; get; }
    }
}