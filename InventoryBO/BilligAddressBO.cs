using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class BilligAddressBO
    {
        public int Id { set; get; }
        public string BillName { set; get; }
        public string BillLastName { set; get; }
        public string BillCompanyName { set; get; }
        public string BillAddress { set; get; }
        public string BillCity { set; get; }
        public string BillEmailAddress { set; get; }
        public int OrderId { set; get; }
        public int UserId { set; get; }
        public string BillNumber { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
    }
}