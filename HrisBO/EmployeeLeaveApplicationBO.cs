using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class EmployeeLeaveApplicationBO
    {
        
            public Int64 Id { set; get; }
            public int LeaveTypeId { set; get; }
            public string LeaveTypeCode { set; get; }
            public string LeaveTypeName { set; get; }
            public DateTime FromDate { set; get; }
            public DateTime ToDate { set; get; }
            public int EmployeeId { set; get; }
            public string EmployeeCode { set; get; }
            public string EmployeeName { set; get; }
            public string LeaveStatus { set; get; }
            public string FirstSecondHalf { set; get; }
            public int Status { set; get; }
            public DateTime CreatedDate { set; get; }
            public int CreatedBy { set; get; }
            public DateTime ModifedDate { set; get; }
            public int ModifedBy { set; get; }
            public string Remarks { set; get; }
             public double TotalLeaves { set; get; }
        public string sStatus { set; get; }
    }
}