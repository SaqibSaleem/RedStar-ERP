using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class StoreSaleSummary
    {
        public Int64 TransactionId { set; get; }
        public int StoreId { set; get; }
        public string StoreName { set; get; }
        public string BillNo { set; get; }
        public DateTime OrderDate { set; get; }
        public double OrderTotal { set; get; }
        public double DiscountValue { set; get; }
        public double NetAmount { set; get; }
        public double PaymentAmount { set; get; }
        public double Balance { set; get; }
        public string PaymentType { set; get; }


    }
}