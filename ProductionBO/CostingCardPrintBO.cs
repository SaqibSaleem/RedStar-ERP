using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class CostingCardPrintBO
    {
        public List<CoastingCardBO> cCoastingCardBO { get; set; }
        public List<FepartmentChemicalBO> cFepartmentChemicalBO { get; set; }
        public List<CastingCardItem> cCastingCardItem { get; set; }
        public List<DepartmentMiscellaneousChargesBO> cDepartmentMiscellaneousChargesBO { get; set; }
        public List<DepartmentOtherInformationBO> cDepartmentOtherInformationBO { get; set; }
        public List<DepartmentPaperGradeBO> cDepartmentPaperGradeBO { get; set; }
        public List<DepartmentWagesBO> cDepartmentWagesBO { get; set; }
    }
}