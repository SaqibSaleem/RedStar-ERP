using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class VendorBO
    {
        public int Id { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public string PhoneNo { set; get; }
        public string MobileNo { set; get; }
        public string EmailAddress { set; get; }
        public int CityId { set; get; }
        public string CityName { set; get; }
        public int StateId { set; get; }
        public string StateName { set; get; }
        public int CountryId { set; get; }
        public string CountryName { set; get; }
        public string Address { set; get; }
        public int Status { set; get; }
        public string sStatus { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifiedBy { set; get; }
        public double OpeningBalance { set; get; }
        public int ChartOfAccountId { set; get; }
        public string ChartOfAccountName { set; get; }
    }
}