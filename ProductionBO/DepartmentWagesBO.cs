using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class DepartmentWagesBO
    {
        public int Id { get; set; }
        public int WagesId { get; set; }
        public string WagesPercentage { get; set; }
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
    }
}