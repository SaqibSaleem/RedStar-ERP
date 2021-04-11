using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class CartDataBO
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int Status { get; set; }
        public int Quantity { get; set; }
        public string sStatus { get; set; }
        public string Name { get; set; }
        public string Picture { get; set; }
        public double SalePrice { get; set; }
        public double Total { get; set; }
        public string SessionId { get; set; }
        public string Attribute { get; set; }
        public int index { get; set; }
        public double GrandTotal { get; set; }
    }
}