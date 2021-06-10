using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ItemLedgerBO
    {
        public List<ItemBO> cItem { set; get; }
        public List<ItemStoreBO> cItemStoreBO { set; get; }
        public List<ItemGrnLedger> cItemGrnLedger { set; get; }


    }
    public class ItemStoreBO {
        public string StoreName { set; get; }
        public string RackNo { set; get; }
        public string Location { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }

    }
        public class ItemGrnLedger
    {
        public int ItemId { set; get; }
        public string Description { set; get; }
        public string BillNo { set; get; }
        public DateTime OrderDate { set; get; }
        public string GatePassNo { set; get; }
        public double Price { set; get; }
        public double GrnQty { set; get; }
        public double AdjQty { set; get; }
        public double ISSUEQty { set; get; }
        public double SaleQty { set; get; }
    }
}