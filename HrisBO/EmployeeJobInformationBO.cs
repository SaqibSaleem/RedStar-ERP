using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class EmployeeJobInformationBO
    {
        public int Id { set; get; }
        public int EmployeeId { set; get; }
        public int FactoryId { set; get; }
        public string FactoryName { set; get; }
        public int GroupId { set; get; }
        public string GroupName { set; get; }
        public int DepartmentId { set; get; }
        public string DepartmentName { set; get; }
        public int DesignationId { set; get; }
        public string DesignationName { set; get; }
        public int GradeId { set; get; }
        public string GradeName { set; get; }
        public int EmployeeCategoryId { set; get; }
        public string EmployeeCategoryName { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public DateTime JobStatusDate { set; get; }
        public int CreatedBy { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string ControlNumber { set; get; }
        public string FullName { set; get; }
        public string JobStatus { set; get; }
        public int ShiftId { set; get; }
        public string ShiftCode { set; get; }
        public string ShiftName { set; get; }
        public DateTime StartTime { set; get; }
        public DateTime EndTime { set; get; }
        public int SalaryPayMethodId { set; get; }
        public string SalaryPayMethodCode { set; get; }

    }
}