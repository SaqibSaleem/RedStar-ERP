using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class StoreRequisitionDetailBO
    {

        public int Id { set; get; }
        public int StoreRequisitionId { set; get; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string JobNo { get; set; }
        public double Quantity { get; set; }
    }
}