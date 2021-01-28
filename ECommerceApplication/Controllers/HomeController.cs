using InventoryBL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryBO;
using System.IO;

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

        public ActionResult Login(string id = null)
        {
            if (id == "1")
            {
                ViewData["Error"] = "Invalid mobile number or password";
            }
            else if (id == "3")
            {
                ViewData["Error"] = "Your account is locked";
            }
            else
            {
                ViewData["Error"] = "";
            }

            return View();
        }
        public ActionResult Register()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        [HttpPost]
        public ActionResult SaveUser(FormCollection collection)
        {
            UserBO objUserBO = new UserBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/UserPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    objUserBO.ProfilePicture = baseUrl + "UserPicture/" + file.FileName;
                }
                else
                {
                    objUserBO.ProfilePicture = "NoUpdate";
                }
            }
            else
            {
                objUserBO.ProfilePicture = "NoUpdate";
            }
            objUserBO.FirstName = collection["FirstName"];
            objUserBO.LastName = collection["LastName"];
            objUserBO.EmailAddress = collection["EmailAddress"];
            objUserBO.UserName = collection["UserName"];
            objUserBO.Password = collection["Password"];
            objUserBO.Role = 1;
            objUserBO.Status = 1;
            objUserBO.CreatedBy = 1;
            objUserBO.CreatedDate = System.DateTime.Now;
            UserBL objUserBL = new UserBL();
            objUserBL.SaveUser(objUserBO);
            return RedirectToAction("Index", "Product");
        }
        [HttpPost]
        public ActionResult CheckUserInfo(FormCollection collection)
        {
            UserBO objUserBO = new UserBO();
            objUserBO.EmailAddress = collection["EmailAddress"];
            UserBL objUserBL = new UserBL();
            objUserBO.Status = Convert.ToInt32(collection["Status"]);
            return Json(objUserBL.CheckUserInfo(objUserBO, objUserBO.EmailAddress), JsonRequestBehavior.AllowGet);


        }
        public ActionResult LoginProcess(FormCollection collection)
        {
            UserBO objUserBO = new UserBO();
            UserBL objUserBL = new UserBL();
            objUserBO.EmailAddress = collection["EmailAddress"];
            objUserBO.Password = collection["Password"];
            DataTable dtUserLogin = objUserBL.UserLogin(objUserBO);
            if (dtUserLogin.Rows.Count > 0)
            {
                if (dtUserLogin.Rows[0]["Status"].ToString() == "1")
                {
                    Session["UserId"] = dtUserLogin.Rows[0]["Id"].ToString();
                    Session["UserName"] = dtUserLogin.Rows[0]["UserName"].ToString();
                    Session["ProfilePicture"] = dtUserLogin.Rows[0]["ProfilePicture"].ToString();
                    return RedirectToAction("Index", "Product");
                }
                else if (dtUserLogin.Rows[0]["Status"].ToString() == "3")
                {
                    return RedirectToAction("Login/3", "Home");
                }
                else
                {
                    return RedirectToAction("Login/1", "Home");
                }
            }
            else
            {
                return RedirectToAction("Login/1", "Home");
            }

        
        }


    }
}