using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GeneralSettingBO
{
    public class FinancialYearBO
    {
        public int Id { set; get; }
        public int YearNo { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
    }
}