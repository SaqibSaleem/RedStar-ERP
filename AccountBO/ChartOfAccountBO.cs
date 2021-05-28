using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountBO
{
    public class ChartOfAccountBO
    {

        public int Id { set; get; }

        public string Code { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public int AccountNatureId { set; get; }
        public string AccountNatureName { set; get; }
        public int ParentAccountId { set; get; }
        public string ParentAccountName { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { get; set; }
    }
}