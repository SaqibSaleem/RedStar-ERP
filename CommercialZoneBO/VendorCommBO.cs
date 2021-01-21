using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CommercialZoneBO
{
    public class VendorCommBO
    {
        public int Id { set; get; }
        public string VendorName { get; set; }
        public string MobileNo { set; get; }
        public string PhoneNumber { set; get; }
        public string EmailAddress { set; get; }
        public string Address { set; get; }
        public double OpeningBalance { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
    }
}