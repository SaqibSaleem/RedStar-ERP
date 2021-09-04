using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class CoastingCardBO
    {
        public Int64 Id { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public int ItemId { get; set; }
        public int BrandId { set; get; }
        public string BrandName { set; get; }
        public int DepartmentId { set; get; }
        public string DepartmentName { set; get; }
        public double TotalCost { get; set; }
        public double CompanySalePrice { get; set; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int CreatedBy { set; get; }
        public string sStatus { set; get; }
    }
}