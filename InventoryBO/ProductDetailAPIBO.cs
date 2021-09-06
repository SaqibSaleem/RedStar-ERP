using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ProductDetailAPIBO
    {
        public int ItemId { set; get; }
        public List<ItemBO> cItemBO { set; get; }
        public List<ItemAttributeBO> ctemAttributeBO { set; get; }
        public List<ItemSpecificationBO> cItemSpecificationBO { set; get; }
        public List<ItemPictureBO> cItemPictureBO { set; get; }
        public List<ItemReviewBO> cItemReviewBO { set; get; }

    }
}