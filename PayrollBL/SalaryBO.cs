using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollBL
{
    public class SalaryBO
    {
        public Int64 SalaryId { set; get; }
        public int YearNo { set; get; }
        public int MonthNo { set; get; }
        public int FactoryId { set; get; }
        public int DepartmentId { set; get; }
        public int ManagerWorkerAll { set; get; }
        public int FortNightNo { set; get; }
        public int WeekNo { set; get; }
    }
}