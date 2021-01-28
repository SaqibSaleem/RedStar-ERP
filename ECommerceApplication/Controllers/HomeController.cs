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

        public ActionResult Login()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

       
    }
}