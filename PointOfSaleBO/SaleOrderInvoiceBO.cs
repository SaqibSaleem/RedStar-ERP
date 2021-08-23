using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PointOfSaleBO
{
    public class SaleOrderInvoiceBO
    {
        public List<SaleOrderPOSBO> cSaleOrderPOSBO { set; get; }
        public List<SaleOrderPOSDetailBO> cSaleOrderPOSDetailBO { set; get; } 

    }
}