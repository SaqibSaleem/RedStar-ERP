using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class SportsClubBO
    {
        public int Id { set; get; }
        public int ResidentId { set; get; }
        public string ResidentNo { get; set; }
        public int SportsId { set; get; }
        public string SportsName { get; set; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }

    }
}