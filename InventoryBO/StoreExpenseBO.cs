using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class StoreExpenseBO
    {
        public int Id { set; get; }
        public string ExpenseName { set; get; }
        public DateTime ExpenseDate { set; get; }
        public double Amount { set; get; }
        public string Description { set; get; }
        public string StoreName { set; get; }
    }
}