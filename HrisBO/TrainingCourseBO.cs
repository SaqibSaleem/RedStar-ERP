using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HrisBO
{
    public class TrainingCourseBO
    {
        public Int64 Id { get; set; }
        public int EmployeeId { get; set; }
        public int CourseId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Remarks { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}