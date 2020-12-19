using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class EmployeeShortLeaveBO
    {
        public Int64 Id { set; get; }
        public int EmployeeIdId { set; get; }
        public string ControlNumber { set; get; }
        public string FullName { set; get; }
        public DateTime ShortLeaveDate { set; get; }
        public DateTime ShortLeaveStartTime { set; get; }
        public DateTime ShorLeaveEndTime { set; get; }
        public string ShortLeaveStatus { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifiedBy { set; get; }
        public string Remarks { set; get; }

    }
}