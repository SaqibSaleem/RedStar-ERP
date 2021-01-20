using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class EmployeeDocumentBO
    {
        public int Id { get; set; }
        public string DocumentTitle { get; set; }
        public string DocumentUrl1 { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string DocumentUrl2 { get; set; }
        public string DocumentUrl3 { get; set; }
        public string DocumentUrl4 { get; set; }
        public string DocumentUrl5 { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }
        public string sStatus { get; set; }
    }
}