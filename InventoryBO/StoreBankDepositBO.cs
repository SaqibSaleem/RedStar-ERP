using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class StoreBankDepositBO
    {
        public int Id { set; get; }
        public double PaidAmount { set; get; }
        public string PaymentType { set; get; }
        public string ChequeNo { set; get; }
        public DateTime ChequeDate { set; get; }
        public DateTime ChequeWithDrawDate { set; get; }
        public DateTime PaymentDate { set; get; }
        public string Notes { set; get; }
        public string StoreName { set; get; }
    }
}