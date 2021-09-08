using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class FepartmentChemicalBO
    {
        public int Id { get; set; }
        public int ChemicalId { get; set; }
        public string ChemicalTypeName { get; set; }
        public double ChemicalRate { get; set; }
        public double ChemicalWeight { get; set; }
        public double ChemicalCost { get; set; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int CreatedBy { set; get; }

        public string sStatus { set; get; }
    }
}