using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class NewsLetterBO
    {
        public int Id { get; set; }
        public int Status { get; set; }
        public String EmailAddress { get; set; }
        public String sStatus { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}