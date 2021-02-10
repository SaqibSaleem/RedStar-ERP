using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class OrderBO
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderNo { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public double OrderTotal { get; set; }
        public string sStatus { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public double SalePrice { get; set; }
        public string Note { get; set; }
    }
}