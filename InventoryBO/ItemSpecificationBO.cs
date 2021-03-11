using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ItemSpecificationBO
    {
        public int Id { set; get; }
        public int ItemId { set; get; }
        public string ItemName { set; get; }
        public string Name { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string Description { set; get; }
        public int SpecificationId { get; set; }
        public string SpecificationName { get; set; }
        public string ItemSpecificationValue { get; set; }
    }
}