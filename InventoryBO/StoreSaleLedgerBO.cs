using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class StoreSaleLedgerBO
    {
        public List<CustomerBO> cCustomerBO { set; get; }
        public List<StoreLedgerBO> cStoreLedgerBO { set; get; }
    }
    public class StoreLedgerBO {
        public DateTime TransactionDetail { set; get; }
        public string Description { set; get; }
        public double DebitAmount { set; get; }
        public double CreditAmount { set; get; }
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
    }
}