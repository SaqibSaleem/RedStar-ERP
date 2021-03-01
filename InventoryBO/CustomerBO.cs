using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class CustomerBO
    {
        public int Id { set; get; }
        public int CustomerTypeId { set; get; }
        public string CustomerTypeName { set; get; }
        public string CustomerName { set; get; }
        public double OpeningBalance { set; get; }
        public string PhoneNo { set; get; }
        public string MobileNo { set; get; }
        public string EmailAddress { set; get; }
        public string TempAddress { set; get; }
        public string PermanentAddress { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public int KeyAccountManagerId { set; get; }
        public string KeyAccountManagerName { set; get; }
        public string CustomerCode { get; set; }
        public string ContactPerson { get; set; }
        public int DiscountTypeId { get; set; }
        public string DiscountTypeName { get; set; }
        public double CreditLimit { get; set; }
        public int FlatPer { get; set; }
        public double Discount { get; set; }
    }
}