using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ItemLedgerBO
    {
        public List<ItemBO> cItem { set; get; }


    }
    public class ItemStoreBO {
        public string StoreName { set; get; }
        public string RackNo { set; get; }
        public string Location { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }

    }
    public class ItemSaleOrderLedger
    {
        public int ItemId { set; get; }
        public string SaleOrderNo { set; get; }
        public DateTime InvoiceDate { set; get; }
        public string GatePassNo { set; get; }
        public double SaleQty { set; get; }


    }
    public class ItemGrnLedger
    {
        public int ItemId { set; get; }
        public string BillNo { set; get; }
        public DateTime OrderDate { set; get; }
        public string PurchaseOrderNo { set; get; }
        public double GrnQty { set; get; }
    }
}