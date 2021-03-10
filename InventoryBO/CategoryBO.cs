using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class CategoryBO
    {
        public Int64 Id { set; get; }
        public Int64 ParentCategoryId { set; get; }
        public int CategoryLevel { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public string Picture { set; get; }
        public int Status { set; get; }
        public string sStatus { set; get; }
        public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifiedBy { set; get; }
        public string ParentCategoryName { set; get; }
        public int AvailableForECom { get; set; }

    }
}