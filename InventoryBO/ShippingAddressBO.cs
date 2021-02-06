using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ShippingAddressBO
    {
        public int Id { set; get; }
        public string ShipName { set; get; }
        public string ShipLastName { set; get; }
        public string ShipCompanyName { set; get; }
        public string ShipAddress { set; get; }
        public string ShipCity { set; get; }
        public int OrderId { set; get; }
        public int UserId { set; get; }
        public string ShipNotes { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
    }
}