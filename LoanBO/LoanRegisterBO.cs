using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LoanBO
{
    public class LoanRegisterBO
    {
        public int Id { get; set; }
        public string ControlNumber { get; set; }
        public string FullName { get; set; }
        public double LoanAmount { get; set; }
        public double InstallmentAmount { get; set; }
        public double LoanBalance { get; set; }
        public DateTime LoanDate { get; set; }
        public double Jan { get; set; }
        public double Feb { get; set; }
        public double Mar { get; set; }
        public double Apr { get; set; }
        public double May { get; set; }
        public double Jun { get; set; }
        public double Jul { get; set; }
        public double Aug { get; set; }
        public double Sept { get; set; }
        public double Oct { get; set; }
        public double Nov { get; set; }
        public double Dec { get; set; }
        public int YearNo { get; set; }
    }
}