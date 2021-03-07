using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class StoreLocatorBO
    {
        public int Id { get; set; }
        public string StoreName { get; set; }
        public string StoreAddress { get; set; }
        public string ContactNo { get; set; }
        public string MobileNo { get; set; }
        public string WhatsappNo { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string StorePicture { get; set; }
        public string EmailAddress { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }
        public string sStatus { get; set; }
    }
}