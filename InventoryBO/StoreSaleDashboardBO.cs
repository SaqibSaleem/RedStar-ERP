using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class StoreSaleDashboardBO
    {
        
       public List<StoreSaleKPI> dStoreSaleKPI { set; get; }
    }
    public class StoreSaleKPI
    {

        public double CashSale { set; get; }
        public double CreditSale { set; get; }
        public double BankDeposit { set; get; }
        public double ExpenseAmount { set; get; }

    }
}