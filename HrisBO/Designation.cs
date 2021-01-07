using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class Designation
    {
        public Int64 Id { set; get; }

        public string Code { set; get; }
        public string DesgnationName { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int SalDeduction { set; get; }
        public int OrderDes { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int CreatedBy { set; get; }
        public string sSalDeduction { set; get; }
        public string sStatus { set; get; }
        public string CodeGen { set; get; }
    }
}