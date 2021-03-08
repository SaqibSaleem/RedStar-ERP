using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CmsBO
{
    public class ECommContentBO
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }
        public string sStatus { get; set; }
        public int ContentTypeId { get; set; }
        public string ContentTypeName { get; set; }
    }
}