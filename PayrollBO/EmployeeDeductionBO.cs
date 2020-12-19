using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollBO
{
    public class EmployeeDeductionBO
    {
        public int Id { set; get; }
        public int EmployeeId { set; get; }
        public int DeductionId { set; get; }
        public string DeductionCode { set; get; }
        public string DeductionName { set; get; }
        public double DeductionAmount { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
    }
}