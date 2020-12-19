using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class EmployeeBankBO
    {
        public int Id { set; get; }
        public int EmployeeId { set; get; }
        public string BankName { set; get; }
        public string BranchName { set; get; }
        public string BranchCode { set; get; }
        public string AccountTitle { set; get; }
        public string AccountNumber { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
    }
}