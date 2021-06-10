using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class InvBankBO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IbanNo { get; set; }
        public int BranchCode { get; set; }
        public int AccountManagerId { get; set; }
        public string AccountManagerName { get; set; }
        public int Status { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }
        public string sStatus { get; set; }
        public int ChartOfAccountId { set; get; }
        public string ChartOfAccountName { set; get; }
    }
}