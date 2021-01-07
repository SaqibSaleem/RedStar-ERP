using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class Department
    {
        public int Id { set; get; }
        public int GroupId { set; get; }
        public string Code { set; get; }
        public string Description { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int Status { set; get; }
        public string Name { set; get; }
        public string sStatus { set; get; }
        public string Area { set; get; }
        public string GroupName { set; get; }
        public string CodeGen { set; get; }
    }
}