using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class StoreRequisitionBO
    {
        public int Id { set; get; }
        public DateTime OrderDate { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public DateTime OrderDueDate { get; set; }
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
        public double TotalQty { set; get; }
        public List<StoreRequisitionDetailBO> StoreReqDetail { set; get; }
        public int DepartmentId { set; get; }
        public string DepartmentName { set; get; }
        public string JobNo { set; get; }
        public string Note { set; get; }
    }
}