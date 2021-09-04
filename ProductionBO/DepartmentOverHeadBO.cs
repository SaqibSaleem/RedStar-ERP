using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class DepartmentOverHeadBO
    {
        public int Id { get; set; }
        public int OverHeadId { get; set; }
        public string OverHeadPercentage { get; set; }
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
    }
}