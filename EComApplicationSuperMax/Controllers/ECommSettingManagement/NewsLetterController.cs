using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryBL;
using InventoryBO;
using System.Data;

namespace EComApplicationSuperMax.Controllers.GeneralSettingManagement
{
    public class NewsLetterController : Controller
    {
        // GET: NewsLetter
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddNewsLetter(FormCollection collection)
        {
            NewsLetterBO objNewsLetterBO = new NewsLetterBO();
            objNewsLetterBO.EmailAddress = collection["EmailAddress"];
            objNewsLetterBO.Status = 1;
            objNewsLetterBO.CreatedDate = System.DateTime.Now;
            NewsLetterBL objNewsLetterBL = new NewsLetterBL();
            return Json(objNewsLetterBL.SaveNewsLetter(objNewsLetterBO), JsonRequestBehavior.AllowGet);

        }
    }
}