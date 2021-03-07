using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class EmployeeAttendanceBO
    {
        public Int64 Id { set; get; }
        public int EmployeeId { set; get; }
        public string ControlNo { set; get; }
        public string FullName { set; get; }
        public int FactoryId { set; get; }
        public string FactoryName { set; get; }
        public int GroupId { set; get; }
        public string GroupName { set; get; }
        public int DepartmentId { set; get; }
        public string DepartmentName { set; get; }
        public int DesignationId { set; get; }
        public string DesignationName { set; get; }
        public int EmployeeCategoryId { set; get; }
        public string EmployeeCategoryName { set; get; }
        public DateTime CheckInTime { set; get; }
        public DateTime CheckOutTime { set; get; }
        public DateTime AttendanceDate { set; get; }
        public int LateIn { set; get; }
        public int EarlyOut { set; get; }
        public int OverTime { set; get; }
        public string AttendanceStatus { set; get; }
        public int ShiftId { set; get; }
        public string ShiftName { set; get; }
        public string ShiftCode { set; get; }
        public DateTime ShiftStartTime { set; get; }
        public DateTime ShiftEndTime { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifedDate { set; get; }
        public int ModifedBy { set; get; }
        public string Remarks { set; get; }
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

        public int ApprovedId { set; get; }
        public int HolidayOT { set; get; }
        public int ApprovedOT { set; get; }
        public int TotalPresent { set; get; }
        public int TotalAbsent { set; get; }
        public int LateSitting { set; get; }
        public DateTime EndDate { set; get; }
    }
}