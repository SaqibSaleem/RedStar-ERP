using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class BloodDonationBO
    {
        public int Id { set; get; }
        public string Name { set; get; }
        public string BloodGroup { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string Address { set; get; }
        public string EmailAddress { set; get; }
        public string MobileNumber { get; set; }
        public DateTime RequiredDate { get; set; }
        public string Detail { get; set; }
        public int ResidentId { get; set; }
    }
}