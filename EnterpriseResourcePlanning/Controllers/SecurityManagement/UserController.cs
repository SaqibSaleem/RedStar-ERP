using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using SecurityBL;

namespace EnterpriseResourcePlanning.Controllers.SecurityManagement
{
    public class UserController : Controller
    {
        // GET: User

        public ActionResult Index(FormCollection collection)
        {
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataTable dt = objSecZoneGateBL.LoadActiveAppSetting();
            ViewData["AppSettingLogin"] = dt;
            Users objUsers = new Users();
            UserBL objUserBL = new UserBL();
            objUsers.UserName = collection["txtUserName"];
            objUsers.UserPassword = collection["txtPassword"];
            objUsers.Status = 1;
            DataTable dtUser = objUserBL.GetUserLogin(objUsers);

            if (dtUser.Rows.Count > 0)
            {
                if (collection["remember"] != null)
                {
                    HttpCookie myCookie = new HttpCookie("Login");
                    myCookie["UserName"] = dtUser.Rows[0]["UserName"].ToString();
                    myCookie["UserPassword"] = dtUser.Rows[0]["UserPassword"].ToString();
                    myCookie.Expires = DateTime.Now.AddDays(1);
                    Response.Cookies.Add(myCookie);
                }
                Session["UserId"] = dtUser.Rows[0]["Id"].ToString();
                Session["ZoneId"] = dtUser.Rows[0]["ZoneId"].ToString();
                Session["UserName"] = dtUser.Rows[0]["UserName"].ToString();
               
                return RedirectToAction("../Home");
            }
            else
            {
                if (collection.Count == 0)
                {
                    ViewBag.NotValidUser = "";
                }
                else
                {
                    ViewBag.NotValidUser = "Invalid Username or Password";
                }

            }
            return View();
        }
        public ActionResult Login()
        {
            ViewBag.DBName = "";
            return View();
        }

        [HttpPost]
        public ActionResult ValidateUser(FormCollection collection)
        {
            Users objUsers = new Users();
            UserBL objUserBL = new UserBL();
            objUsers.UserName = collection["txtUserName"];
            objUsers.UserPassword = collection["txtPassword"];
            objUsers.Status = 1;
            DataTable dtUser = objUserBL.GetUserLogin(objUsers);

            if (dtUser.Rows.Count > 0)
            {
                if (collection["remember"] != null)
                {
                  //  HttpCookie myCookie = new HttpCookie("Login");
                  //  myCookie["UserName"] = dtUser.Rows[0]["UserName"].ToString();
                 //   myCookie["UserPassword"] = dtUser.Rows[0]["UserPassword"].ToString();
                 //   myCookie.Expires = DateTime.Now.AddDays(1);
                 //   Response.Cookies.Add(myCookie);
                }
                Session["UserId"] = dtUser.Rows[0]["Id"].ToString();
                Session["ZoneId"] = dtUser.Rows[0]["ZoneId"].ToString();
                return RedirectToAction("../Home");
            }
            else
            {
                ViewBag.NotValidUser = "Invalid Username or Password";
            }
            return RedirectToAction("Index");
        }
        public ActionResult Logout()
        {
            Session.Abandon();
            return RedirectToAction("../User");
        }
      
        public ActionResult LoginMobileApp(Users objUsersBO)
        {

           // Users objUsersBO = new Users();
           // objUsersBO.UserName=
            UserBL objUserBL = new UserBL();
         
            return Json(objUserBL.GetUserLoginMobileApp(objUsersBO), JsonRequestBehavior.AllowGet);
        }
    }
}