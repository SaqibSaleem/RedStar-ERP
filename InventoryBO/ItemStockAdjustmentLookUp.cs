using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ItemStockAdjustmentLookUp
    {
        public List<ItemStockAdjustmentItem> iItemStockAdjustmentItem { get; set; }
        public List<ItemStockAdjustmentReason> iItemStockAdjustmentReason { get; set; }
    }
    public class ItemStockAdjustmentItem
    {
        public int Id { get; set; }
        public string Code { get; set; }
    }
    public class ItemStockAdjustmentReason
    {
        public int Id { get; set; }
        public string Reason { get; set; }
    }
}