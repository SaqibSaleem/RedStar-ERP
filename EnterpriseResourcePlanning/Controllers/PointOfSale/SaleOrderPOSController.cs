using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using PointOfSaleBL;
using PointOfSaleBO;
namespace EnterpriseResourcePlanning.Controllers.PointOfSale
{
    public class SaleOrderPOSController : Controller
    {
        // GET: SaleOrderPOS
        public ActionResult Index()
        {
            SaleOrderPOSLookupBO objPointOfSaleBO = new SaleOrderPOSLookupBO();
            SaleOrderPOSLookupBL objSaleOrderPOSLookupBL = new SaleOrderPOSLookupBL();
            return View(objSaleOrderPOSLookupBL.POSLookup().ToList());
        }
    }
}