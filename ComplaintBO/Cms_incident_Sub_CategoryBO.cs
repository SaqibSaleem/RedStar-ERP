using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ComplaintBO
{
    public class Cms_incident_Sub_CategoryBO
    {
        public int Id { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int IncidentId { set; get; }
        public string IncidentName { set; get; }
        public string sStatus { set; get; }
    }
}