using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class WagesBO
    {
        public Int64 Id { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public double Price { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        //public double Price { get; set; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int CreatedBy { set; get; }
        public string sStatus { set; get; }
    }
}