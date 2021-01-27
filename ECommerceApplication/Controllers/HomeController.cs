using InventoryBL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ECommerceApplication.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.LoadIndexLookup();
            ViewData["Index"] = ds;
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Shop()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        public ActionResult Product_Detail()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
    }
}