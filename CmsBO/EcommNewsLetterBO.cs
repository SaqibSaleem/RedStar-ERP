using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CmsBO
{
    public class EcommNewsLetterBO
    {
        public int Id { get; set; }
        public int Status { get; set; }
        public String Title { get; set; }
        public String NewsLetterFile { get; set; }
        public String sStatus { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}