using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class GradeBO
    {
        public int Id { get; set; }
        public string GradeName { get; set; }
        public double CommissionRate { get; set; }
        public string Type { get; set; }
        public string Description { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string GradeScale { get; set; }
        public decimal SalaryFrom { get; set; }
        public decimal salaryTo { get; set; }

    }
}