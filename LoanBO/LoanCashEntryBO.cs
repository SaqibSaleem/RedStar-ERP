using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LoanBO
{
    public class LoanCashEntryBO
    {
        public int Id { set; get; }
        public int EmployeeId { set; get; }
        public string EmployeeName { set; get; }
        public int LoanId { set; get; }
        public string LoanName { set; get; }
        public double LoanAmount { set; get; }
        public double LoanBalance { set; get; }
        public DateTime LoanDate { set; get; }
        public double InstallmentAmount { set; get; }
        public double CashAmount { set; get; }
        public string LaonMarkup { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
    }
}