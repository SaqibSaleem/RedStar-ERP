using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CmsBO
{
    public class DocumentBO
    {
        public int Id { get; set; }
        public string DocumentName { get; set; }
        public string DocumentUrl { get; set; }
        public int DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }
        public string sStatus { get; set; }
    }
}