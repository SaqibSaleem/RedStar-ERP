using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class ResidentInterestBO
    {
        public int Id { set; get; }
        public int ResidentId { set; get; }
        public string ResidentNo { set; get; }
        public string InterestName { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int InterestId { set; get; }
        public string sStatus { set; get; }
    }
}