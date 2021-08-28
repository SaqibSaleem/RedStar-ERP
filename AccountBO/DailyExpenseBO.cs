using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountBO
{
    public class DailyExpenseBO
    {
        public int Id { set; get; }
        public int ExpenseId { set; get; }
        public string ExpenseName { set; get; }
        public DateTime ExpenseDate { set; get; }
        public double Quantity { set; get; }
        public double Amount { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string Description { set; get; }
        public int ChartOfAccountId { set; get; }
        public string ChartOfAccount { set; get; }
        public string ReffDocNo { set; get; }
    }
}