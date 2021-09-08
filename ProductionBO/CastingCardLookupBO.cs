using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProductionBO
{
    public class CastingCardLookupBO
    {
        public List<CastingCardItem> cCastingCardItem { get; set; }
        public List<CastingCardDepartment> cCastingCardDepartment { get; set; }
        public List<CastingCardBrand> cCastingCardBrand { get; set; }
        public List<PaperGradeBO> cPaperGradeBO { get; set; }
        public List<ChemicalTypeBO> cChemicalTypeBO { get; set; }
        public List<WagesBO> cWagesBO { get; set; }
        public List<OverHeadBO> cOverHeadBO { get; set; }
    }
    public class CastingCardItem
    {
        public int Id { get; set; }
        public string Code { set; get; }
        public string Name { set; get; }
        public string BarCode { get; set; }
        public double SalePrice { get; set; }
        public string BrandName { get; set; }
        public int BrandId { get; set; }
        public double Quantity { get; set; }
        public double TotalPrice { get; set; }
    }
    public class CastingCardDepartment
    {
        public int Id { get; set; }
        public string Name { set; get; }
    }
    public class CastingCardBrand
    {
        public int Id { get; set; }
        public string Name { set; get; }
    }


}