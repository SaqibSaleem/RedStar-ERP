using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ProductDiscountBO
    {
        public int Id { get; set; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string DiscountPerFlat { set; get; }
        public double Amount { set; get; }
        public int OneTime { get; set; }
        public int MultipleTime { get; set; }
        public string CouponCode { get; set; }
        public DateTime CouponExpiry { get; set; }
        public int ApplyOnCart { get; set; }
        public int ApplyOnProduct { get; set; }
    }
}