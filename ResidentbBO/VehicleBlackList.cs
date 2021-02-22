using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class VehicleBlackList
    {

        public Int64 Id { set; get; }
        public string VehicleNo { set; get; }
        public DateTime BlackListDate { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifiedBy { set; get; }
        public string Reason { set; get; }

        public string sStatus { set; get; }
    }
}