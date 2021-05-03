using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollBO
{
    public class PayrollEmployeeAllowanceDetailBO
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string ControlNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string EmployeeCategoryName { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public double FIX { get; set; }
        public double ConveyanceAllowance { get; set; }
        public double OtherAllowance { get; set; }
        public double OverTime { get; set; }
        public double FoodAllowance { get; set; }
        public double HouseAllowance { get; set; }
        public double MobileAllowance { get; set; }
        public double MedicalAllowance { get; set; }
        public double CarAllowance { get; set; }
        public double Arrears { get; set; }
        public double Bonus { get; set; }
        public double FuelAllowance { get; set; }
        public double SpecialAllowance { get; set; }
        public double Zakat_Donation { get; set; }
    }
}