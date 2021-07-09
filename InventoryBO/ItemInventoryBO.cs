using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ItemInventoryBO
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string BarCode { get; set; }
        public double SalePrice { get; set; }
        public double PurchasePrice { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public string ItemTypeName { get; set; }
        public double SaleQty { get; set; }
        public double GrnQty { get; set; }

        public double OpeningBalance { get; set; }
        public double AdjQty { get; set; }
        public double IssueQty { get; set; }

    }
}