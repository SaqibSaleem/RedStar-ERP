using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class RatingBO
    {
        public int Id { set; get; }
        public int ItemId { set; get; }
        public int UserId { set; get; }
        public string Name { set; get; }
        public string Review { set; get; }
        public string EmailAddress { set; get; }
        public int Status { set; get; }
        public string sStatus { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifiedBy { set; get; }
    }
}