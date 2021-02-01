using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class AddEmployeeAttendenceBO
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string ControlNo { get; set; }
        public string FullName { get; set; }
        public int FactoryId { get; set; }
        public string FactoryName { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
        public int EmployeeCategoryId { get; set; }
        public string EmployeeCategoryName { get; set; }
        public string CheckInTime { get; set; }
        public string CheckOutTime { get; set; }
        public DateTime AttendanceDate { get; set; }
        public int LateIn { get; set; }
        public int EarlyOut { get; set; }
        public int OverTime { get; set; }
        public string AttendanceStatus { get; set; }
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
        public string ShiftCode { get; set; }
        public DateTime ShiftStartTime { get; set; }
        public DateTime ShiftEndTime { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string Remarks { get; set; }
        public int MonthNo { set; get; }
        public int YearNo { set; get; }
        public int WeekNo { set; get; }
        public int FortNightNo { set; get; }
        public int ExtraTime { set; get; }
        public int WorkingMin { set; get; }
        public int PaidMin { set; get; }
        public int UnPaidMin { set; get; }
        public int TerminalId { set; get; }
        public int AttAutoManual { set; get; }
        public int LeaveTypeId { set; get; }
        public string LeaveCode { set; get; }
        public string LeaveStatus { set; get; }
        public string FirstSecondHalf { set; get; }
        public int ApprovedOTHrs { set; get; }
        public int ApproveId { set; get; }
        public int HolidayOT { set; get; }

    }
}