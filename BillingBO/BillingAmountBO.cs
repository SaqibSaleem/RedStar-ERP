using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BillingBO
{
    public class BillingAmountBO
    {
        public int Id { set; get; }
        public int BillingCategoryId { set; get; }
        public string BillingCategoryName { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public decimal Amount { set; get; }
        public string sStatus { set; get; }
    }
}