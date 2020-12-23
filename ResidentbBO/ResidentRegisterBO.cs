using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class ResidentRegisterBO
    {
        public int Id { get; set; }
        public int ResidentId { get; set; }
        public string ResidentNo { get; set; }
        public int ResidentTypeId { get; set; }
        public string ResidentTypeName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ProfilePicture { get; set; }
        public string AboutMe { get; set; }
        public string EmailAddress { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string LandLineNo { get; set; }
        public string MobileNo { get; set; }
        public int ProfessionId { get; set; }
        public string ProfessionName { get; set; }
        public int InterestId { get; set; }
        public string InterestName { get; set; }
        public string CNICNo { get; set; }
        public int Status { set; get; }
        public string sStatus { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifiedBy { set; get; }
        public int OTP { set; get; }
        public string BloodGroup { get; set; }
        public string RndNo { get; set; }
        public int TotalNumberOfResident { set; get;  }
        public string TanentAgreement { set; get; }
        public string BlockNo { set; get; }
        public string ResidentPropertyTypeName { set; get; }
        public string ResidentPropertyBlock { set; get; }
        public int IsOwner { set; get; }
    }
}