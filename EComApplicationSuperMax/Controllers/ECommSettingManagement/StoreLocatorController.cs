using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryBL;
using InventoryBO;

namespace EComApplicationSuperMax.Controllers.ECommSettingManagement
{
    public class StoreLocatorController : Controller
    {
        // GET: StoreLocator
        public ActionResult Index()
        {
            StoreLocatorBL objStoreLocatorBL = new StoreLocatorBL();
            DataSet dsa = objStoreLocatorBL.LoadStoreLocatorDS();
            ViewData["StoreLocator"] = dsa;
            return View();
        }
        public ActionResult LoadStoreLocator()
        {
            StoreLocatorBL objStoreLocatorBL = new StoreLocatorBL();
            return Json(objStoreLocatorBL.LoadStoreLocator(), JsonRequestBehavior.AllowGet);
        }
    }
}