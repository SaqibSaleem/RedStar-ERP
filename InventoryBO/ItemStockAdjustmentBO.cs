using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ItemStockAdjustmentBO
    {
        public int Id { set; get; }
        public int ItemId { set; get; }
        public string ItemCode { set; get; }
        public int ReasonId { set; get; }
        public string Reason { set; get; }
        public double Quantity { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
    }
}