using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountBO
{
    public class LedgerEntriesBO
    {
        public int Id { get; set; }
        public string DocNo { get; set; }
        public DateTime BookingDate { get; set; }
        public string Notes { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string AccountName { get; set; }
        public int AccountId { get; set; }
        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
    }
}