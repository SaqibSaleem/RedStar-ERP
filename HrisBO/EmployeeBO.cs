using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class EmployeeBO
    {
        public  Int64 Id { set; get; }
        public string FullName { set; get; }
        public string FatherName { set; get; }
        public string ControlNumber { set; get; }
        public string PFNumber { set; get; }
        public string Address { set; get; }
        public DateTime DateOfJoining { set; get; }
        public DateTime DateOfBirth { set; get; }
        public string PresentAddress { set; get; }
        public string AddressOfNative { set; get; }
        public int NationalityId { set; get; }
        public string NationalityName{ set; get; }
        public int ReligionId { set; get; }
        public string ReligionName { set; get; }
        public string MartialStatus { set; get; }
        public string EOBIPESSINo { set; get; }
        public string CNic { set; get; }
        public string MobileNumber { set; get; }
        public string PhoneNumber { set; get; }
        public string EmailAddress { set; get; }
        public string JobStatus { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int EmployeeTypeId { set; get; }
        public string EmployeeTypeName { set; get; }
        public string Description { set; get; }
        public int isNTN { set; get; }
        public int isEOBI { set; get; }
        public int isSSN { set; get; }
        public int isPF { set; get; }
        public int isOverTime { set; get; }
        public int isHoliday { set; get; }
        public string AccNumber { set; get; }
        public string NTNNumber { set; get; }
        public string SSNNumber { set; get; }
        public DateTime JobStatusDate { set; get; }
        public DateTime DateOfConfirmation { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string Picture { set; get; }
        public int CityId { set; get; }
        public string CityName { set; get; }
        public int StateId { set; get; }
        public string StateName { set; get; }
        public int CountryId { set; get; }
        public string CountryName { set; get; }
        public string sStatus { set; get; }
        public int CreatedBy { set; get; }
        public string BloodGroup { get; set; }
        public string FamilyName { get; set; }
        public string NextOfKin { get; set; }
        public int NextOfKinId { get; set; }
        public string KinName { get; set; }
        public string SecutityCardNo { get; set; }
        public string EmergencyPhone { get; set; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string AttendanceMachineNumber { set; get; }
        public int EmployeeEducationId { set; get; }
        public int EmployeeFamilyId { set; get; }
        public int EmployeeRefferencId { set; get; }
    }
}