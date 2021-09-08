using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class DepartmentPaperGradeBO
    {
        public int Id { get; set; }
        public int PaperGradeId { get; set; }
        public string PaperGradeName { get; set; }
        public double PaperRate { get; set; }
        public double PaperWeight { get; set; }
        public double PaperHeight { get; set; }
        public double PaperCrease { get; set; }
        public double NoOfCrease { get; set; }
        public double PaperCost { get; set; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int CreatedBy { set; get; }

        public string sStatus { set; get; }
    }
}