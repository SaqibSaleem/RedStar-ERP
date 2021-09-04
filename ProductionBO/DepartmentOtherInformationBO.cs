using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class DepartmentOtherInformationBO
    {
        public int Id { get; set; }
        public string ULCoverUnit { get; set; }
        public double ULCoverPlateWeight { get; set; }
        public double JaliGolaWight { get; set; }
        public double TotalFilterWeight { get; set; }
        public double ProductivityPerDay { get; set; }
        public double MasterPacking { get; set; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int CreatedBy { set; get; }
        public string sStatus { set; get; }
    }
}