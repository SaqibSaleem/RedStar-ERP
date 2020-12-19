using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollBO
{
    public class AllowanceBO
    {
        public int Id { set; get; }
        public string AllowanceName { set; get; }
        public string AllowanceCode { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
    }
}