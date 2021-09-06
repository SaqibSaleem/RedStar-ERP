using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Cors;
using System.Web.Mvc;
using InventoryBL;
using InventoryBO;
namespace EnterpriseResourcePlanning.Controllers.ECommerceManagement
{
    public class MobileAppController : Controller
    {
        // GET: MobileApp
        public ActionResult Index()
        {
            return View();
        }
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public ActionResult HomePageAPI()
        {
            // return View();
            ItemBL objItemBL = new ItemBL();
            var jsonResult = Json(objItemBL.HomePageAPI(), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public ActionResult ProductDetailAPI(ProductDetailAPIBO pObjProductDetailAPIBO)
        {

            ItemBL objItemBL = new ItemBL();
            var jsonResult = Json(objItemBL.ProductDetailAPI(pObjProductDetailAPIBO), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
    }
}