using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class EmployeeLeaveReportBO
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string ControlNumber { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public string EmployeeCategoryName { get; set; }
        public string YearNo { get; set; }
        public int G { get; set; }
        public int CL { get; set; }
        public int OT { get; set; }
        public int A { get; set; }
        public int OF { get; set; }
        public int SL { get; set; }
        public int P { get; set; }
    }
}