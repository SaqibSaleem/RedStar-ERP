using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CmsBL;
using CmsBO;

namespace EComApplicationSuperMax.Controllers.ECommSettingManagement
{
    public class FAQController : Controller
    {
        // GET: FAQ
        public ActionResult FAQ()
        {
            EcommFaqBL objEcommFaqBL = new EcommFaqBL();
            DataTable dt = objEcommFaqBL.LoadEcommFaqLookup();
            ViewData["FAQ"] = dt;
            return View();
        }
    }
}