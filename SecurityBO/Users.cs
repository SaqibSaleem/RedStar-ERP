using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SecurityBO
{
    public class Users
    {
        public Int64 Id { set; get; }
        public string UserName { set; get; }
        public string UserPassword { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ZoneId { set; get; }
        public DateTime ModifiedDateTime { set; get; }
        public int CreatedBy { set; get; }
        public int ModifiedBy { set; get; }
        public string ZoneName { get; set; }
        public string sStatus { set; get; }
        public bool Remember { get; set; }
        public int BranchId { set; get; }
        public string BranchName { get; set; }


    }
}