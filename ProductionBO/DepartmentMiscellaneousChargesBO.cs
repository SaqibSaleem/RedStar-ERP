using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class DepartmentMiscellaneousChargesBO
    {
        public int Id { get; set; }
        public int MiscellaneousChargesId { get; set; }
        public string MiscellaneousChargesPercentage { get; set; }
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
    }
}