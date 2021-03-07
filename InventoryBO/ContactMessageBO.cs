using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ContactMessageBO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string EmailAddress { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string sStatus { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }
    }
}