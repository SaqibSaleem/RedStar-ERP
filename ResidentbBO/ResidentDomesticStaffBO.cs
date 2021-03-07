using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class ResidentDomesticStaffBO
    {
        public int Id { get; set; }
        public int ResidentId { get; set; }
        public string ResidentNo { get; set; }
        public string FullName { get; set; }
        public string FatherName { get; set; }
        public DateTime DOB { get; set; }
        public string CNIC { get; set; }
        public string Address { get; set; }
        public string BloodGroup { get; set; }
        public string MobileNo { get; set; }
        public string AlternateContactNo { get; set; }
        public int EmployeementTypeId { get; set; }
        public string EmployeementType { get; set; }
        public string CNICFront { get; set; }
        public string CNICBack { get; set; }
        public string Picture { get; set; }
        public string PoliceNOC { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }
        public string sStatus { set; get; }
        public string NextOfKin { set; get; }
        public string SecCardNo { set; get; }
        public string Gender { set; get; }
        public string InHousePartTime { set; get; }
        public DateTime CardExpiryDate { set; get; }

        public string Remarks { get; set; }
        public int RemarksStatus { get; set; }
    }
}