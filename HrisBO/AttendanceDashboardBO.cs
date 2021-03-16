using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class AttendanceDashboardBO
    {
        public List<AttendanceSummary> DAttendanceSummary { set; get; }
        public List<DepartmentPresent> DDepartmentPresent { set; get; }
        public List<DepartmentAbsent> DDepartmentAbsent { set; get; }
        public List<MonthWisePresentAbsent> DMonthWisePresentAbsent { set; get; }
    }
    public class AttendanceSummary
    {
        public int TotalEmployee { set; get; }
        public int TotalPresentEmployee { set; get; }
        public int TotalAbsentEmployee { set; get; }
        public int TotalLeavesEmployee { set; get; }
        public int TotalLateIn { set; get; }
        public int TotalEarlyOut { set; get; }
        public int TotalExtraTime { set; get; }
    }
    public class DepartmentPresent
    {
        public string DepartmentName { set; get; }
        public int PresentEmployee { set; get; }
    }
    public class DepartmentAbsent
    {
        public string DepartmentName { set; get; }
        public int AbsentEmployee { set; get; }
    }
    public class MonthWisePresentAbsent
    {
        public string AttendanceStatus { set; get; }
        public int January { set; get; }
        public int February { set; get; }
        public int March { set; get; }
        public int April { set; get; }
        public int May { set; get; }
        public int June { set; get; }
        public int July { set; get; }
        public int August { set; get; }
        public int September { set; get; }
        public int Octobor { set; get; }
        public int November { set; get; }
        public int December { set; get; }
    }
}