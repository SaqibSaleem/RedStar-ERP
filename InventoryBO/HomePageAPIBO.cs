using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GeneralSettingBO;
namespace InventoryBO
{
    public class HomePageAPIBO
    {
       
        public List<ItemBO> cItemBO { set; get; }
        public List<CategoryBO> cCategoryBO { set; get; }
        public List<BrandBO> cBrandBO { set; get; }
        public List<AppHeaderSliderImageBO> cAppHeaderSliderImageBO { set; get; }
        public List<ItemBO> cFeaturedItemBO { set; get; }

    }
}