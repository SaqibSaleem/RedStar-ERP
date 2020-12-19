using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SecurityBO
{
    public class SecZoneGate
    {
        public Int64 Id { set; get; }
        public Int64 ZoneId { set; get; }
        public Int64 FormId { set; get; }
        public bool AddRight { set; get; }
        public bool EditRight { set; get; }
        public bool DeleteRight { set; get; }
        public bool ViewRight { set; get; }
        public bool PrintRight { set; get; }

        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifiedBy { set; get; }

    }
}