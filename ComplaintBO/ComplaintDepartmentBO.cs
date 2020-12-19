using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ComplaintBO
{
    public class ComplaintDepartmentBO
    {
        public int Id { set; get; }
        public string Code { get; set; }
        public string Name { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public int ComplaintTypeId { get; set; }
        public string ComplaintTypeName { get; set; }
    }
}