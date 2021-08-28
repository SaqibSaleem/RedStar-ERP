using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PointOfSaleBO
{
    public class SaleOrderPOSBO
    {
        public Int64 Id { set; get; }
        public DateTime OrderDate { set; get; }
        public int CustomerId { set; get; }
        public int EmployeeId { set; get; }
        public string BillNo { set; get; }
        public int DiscountId { set; get; }
        public string DiscountType { set; get; }
        public double DiscountValue { set; get; }
        public double OrderTotal { set; get; }
        public double DiscountTotal { set; get; }
        public double SaleTax { set; get; }
        public double NetAmountNetAmount { set; get; }
        public double NetAmount { set; get; }
        public string BankName { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public int BranchId { set; get; }
        public int YearNo { set; get; }
        public int FinancialYearId { set; get; }
        public double PointAwarded { set; get; }
        public double RedeemPoint { set; get; }
        public double RedeemAmount { set; get; }
        public int PyamentTypeId { set; get; }
        public string PaymentType { set; get; }
        public double PaymentAmount { set; get; }
        public double Balance { set; get; }
        public string RetailWholeSale { set; get; }
        public double Commission { set; get; }
        public double CommissionValue { set; get; }
        public int CompanyId { set; get; }
        public string RefundInvoiceNo { set; get; }
        public string Note { set; get; }
        public string CustomerName { get; set; }
        public string MobileNo { get; set; }
        public string TempAddress { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}