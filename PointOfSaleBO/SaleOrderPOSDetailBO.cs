using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PointOfSaleBO
{
    public class SaleOrderPOSDetailBO
    {
        public Int64 Id { set; get; }
        public Int64 SaleOrderId { set; get; }
        public int ProductId { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public int UnitId { set; get; }
        public string UnitValue { set; get; }
        public double SalePrice { set; get; }
        public double PurchasePrice { set; get; }
        public double Quantity { set; get; }
        public double Discount { set; get; }
        public double TotalAmount { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public int BranchId { set; get; }
        public double SalesTax { set; get; }
        public double DiscountPer { set; get; }
        public int CategoryId { set; get; }
        public string CategoryName { set; get; }
        public int BrandId { set; get; }
        public string BrandName { set; get; }
        public double PointRedeem { set; get; }
        public double RedeemAmount { set; get; }
        public double SaleTaxPrice { set; get; }
        public double SalesTaxValue { set; get; }
        public int CompanyId { set; get; }
        public int EmployeeId { set; get; }
        public double Commission { set; get; }
        public double CommissionValue { set; get; }
        public int AssortmentId { set; get; }
        public string Category { set; get; }
        public string SizeValue { set; get; }
        public string SizeRange { set; get; }
        public int RefundClaimNormal { set; get; }
        public int ProjectId { set; get; }
        public string ProjectName { set; get; }
        public int SubCategoryId { set; get; }
        public string SubCateName { set; get; }
        public int DisPerFlatInd { set; get; }
        public string ProductDescription { set; get; }
        public string ProductNameUr { set; get; }
        public double PricePerUnit { set; get; }
        public double QtyPerUnit { set; get; }

    }
}