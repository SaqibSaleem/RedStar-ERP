using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class StoreSaleInvoiceBO
    {
        public List<StoreSaleInvBO> cStoreSaleInvBO { set; get; }
        public List<StoreSaleInvDetailBO> cStoreSaleInvDetailBO { set; get; }

    }
    public class StoreSaleInvBO
    {
        public  Int64 Id { set; get; }
        public DateTime OrderDate { set; get; }
        public string BillNo { set; get; }
        public string DiscountType { set; get; }
        public double DiscountValue { set; get; }
        public double OrderTotal { set; get; }
        public double DiscountTotal { set; get; }
        public double SaleTax { set; get; }
        public double NetAmount { set; get; }
        public string PaymentType { set; get; }
        public double PaymentAmount { set; get; }
        public string VehicleTypeName { set; get; }
        public string MobileNumber { set; get; }
        public string CustomerName { set; get; }
        public string VehicleNumber { set; get; }
        public double OliMilage { set; get; }
        public double CurrentMilage { set; get; }
        public double DuaMilage { set; get; }
        public DateTime PendingOilDate { set; get; }
        public  double AvgMilage { set; get; }

    }
    public class StoreSaleInvDetailBO
    {
        public Int64 Id { set; get; }
        public Int64 SaleOrderId { set; get; }
        public int ProductId { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public double SalePrice { set; get; }
        public double Quantity { set; get; }
        public double Discount { set; get; }
        public double TotalAmount { set; get; }
        public double SaleTax { set; get; }
        public string CategoryName { set; get; }
        public string BrandName { set; get; }
        public double PricePerUnit { set; get; }
        public double QtyPerUnit { set; get; }
    }
}