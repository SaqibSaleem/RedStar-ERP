using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class EmployeeProgramTourBO
    {
        public Int64 Id { set; get; }
        public int EmployeeId { set; get; }
        public DateTime ProgramFromDate { set; get; }
        public DateTime ProgramToDate { set; get; }
        public string ProgramIn { set; get; }
        public string ProgramFrom { set; get; }
        public string ProgramTo { set; get; }
        public string VendorName { set; get; }
        public string Subject { set; get; }
        public string Remarks { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifiedBy { set; get; }
        public double FromKM { set; get; }
        public double ToKM { set; get; }
        public double PerKMCharges { set; get; }
        public double TotalKMCharges { set; get; }
        public double TotalCharges { set; get; }
        public DateTime ProgramFromTime { set; get; }
        public DateTime ProgramToTime { set; get; }
    }
}