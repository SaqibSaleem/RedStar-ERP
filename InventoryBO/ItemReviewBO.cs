using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ItemReviewBO
    {
        public int Id { set; get; }
        public string Name { set; get; }
        public string EmailAddress { set; get; }
        public string Review { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ItemId { set; get; }
    }
}