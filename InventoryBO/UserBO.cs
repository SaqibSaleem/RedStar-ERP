using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class UserBO
    {
        public int Id { set; get; }
        public string FirstName { get; set; }
        public string LastName { set; get; }
        public string EmailAddress { set; get; }
        public string MobileNo { set; get; }
        public string Password { set; get; }
        public int Role { set; get; }
        public string ProfilePicture { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string rRole { set; get; }
    }
}