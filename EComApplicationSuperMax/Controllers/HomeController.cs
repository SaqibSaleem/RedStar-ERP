using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EComApplicationSuperMax.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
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
        public ActionResult Login()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
        public ActionResult Register()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
        [HttpPost]
        public ActionResult SaveUser(FormCollection collection)
        {
            //UserBO objUserBO = new UserBO();
            //objUserBO.FirstName = collection["FirstName"];
            //objUserBO.LastName = collection["LastName"];
            //objUserBO.EmailAddress = collection["EmailAddress"];
            //objUserBO.UserName = collection["UserName"];
            //objUserBO.Password = collection["Password"];
            //objUserBO.ProfilePicture = "Url";
            //objUserBO.Role = 1;
            //objUserBO.Status = 1;
            //objUserBO.CreatedBy = 1;
            //objUserBO.CreatedDate = System.DateTime.Now;
            //UserBL objUserBL = new UserBL();
            //objUserBL.SaveUser(objUserBO);
            return RedirectToAction("Index", "Home");
        }

    }
}