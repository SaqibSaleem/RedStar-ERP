using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ComplaintBO
{
    public class ResidentComplaintRegisterBO
    {
        public int Id { set; get; }
        public int ComplaintTypeId { get; set; }
        public string ComplaintTypeName { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public int NatureId { get; set; }
        public string NatureName { get; set; }
        public DateTime ComplaintDate { get; set; }
        public string Description { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public int ResidentId { get; set; }
        public string ResidentNo { get; set; }

    }
}