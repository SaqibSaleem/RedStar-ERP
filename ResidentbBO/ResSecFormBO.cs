using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class ResSecFormBO
    {
        public int Id { get; set; }
        public int ResidentId { set; get; }
        public string ResidentNo { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int RelationId { set; get; }
        public string RelationName { set; get; }
        public string MobileNo { get; set; }
        public string CnicFront { get; set; }
        public string CnicBack { get; set; }
        public int Status { get; set; }
        public string sStatus { get; set; }
    }
}