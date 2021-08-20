using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using System.Web.Http.Cors;
namespace EnterpriseResourcePlanning.Controllers.SecurityManagement
{
    public class UserController : Controller
    {
        // GET: User

        public ActionResult Index(FormCollection collection)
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
                    HttpCookie myCookie = new HttpCookie("Login");
                    myCookie["UserName"] = dtUser.Rows[0]["UserName"].ToString();
                    myCookie["UserPassword"] = dtUser.Rows[0]["UserPassword"].ToString();
                    myCookie.Expires = DateTime.Now.AddDays(1);
                    Response.Cookies.Add(myCookie);
                }
                Session["UserId"] = dtUser.Rows[0]["Id"].ToString();
                Session["ZoneId"] = dtUser.Rows[0]["ZoneId"].ToString();
                Session["UserName"] = dtUser.Rows[0]["UserName"].ToString();
                Session["BranchId"] = dtUser.Rows[0]["BranchId"].ToString();
                Session["CompanyId"] = dtUser.Rows[0]["CompanyId"].ToString();
                
                HttpCookie cookie;
                cookie = Request.Cookies["StoredURLFromLastSession"];
                if(cookie==null)
                {
                    if (Session["ZoneId"].ToString() == "10002")
                    {
                        return RedirectToAction("../ResidentDashboard");
                    }
                    else
                    {
                        return RedirectToAction("../Home");
                    }
                }
                else
                {
                    SecZoneGate objSecZoneGateBO = new SecZoneGate();
                    objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
                    objSecZoneGateBO.FormId = 10017;
                    SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
                    DataTable dtSecurity = objSecZoneGateBL.LoadSecurityByZoneFormId(objSecZoneGateBO);
                    DataSet dsLeftMenu = objSecZoneGateBL.LoadLeftMenu(objSecZoneGateBO);
                    ViewData["dsLoadMenu"] = dsLeftMenu;
                    ViewData["leftmenu"] = "";
                    ViewData["leftmenuOpen"] = "";
                    if (dsLeftMenu.Tables[2].Rows.Count > 0)
                    {
                        Session["WebLogo"] = dsLeftMenu.Tables[2].Rows[0]["AppLogo"].ToString();
                        Session["WebTitle"] = dsLeftMenu.Tables[2].Rows[0]["AppTitle"].ToString();
                        Session["WebCopyRights"] = dsLeftMenu.Tables[2].Rows[0]["CopyRights"].ToString();
                    }
                    else
                    {
                        Session["WebLogo"] = "";
                        Session["WebTitle"] = "";
                        Session["WebCopyRights"] = "";
                    }
                    SecZoneGateBL SecZoneGateBL = new SecZoneGateBL();
                    DataTable dt = SecZoneGateBL.LoadActiveAppSetting();
                    ViewData["AppSetting"] = dt;
                    ViewData["UserName"] = Session["UserName"].ToString();
                    String StoredURLFromLastSession = cookie["LastVisited"];
                    return RedirectToAction("../"+ StoredURLFromLastSession);
                }
                
              //  return RedirectToAction("../Home");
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
                Session["UserName"] = dtUser.Rows[0]["UserName"].ToString();
              
                //return RedirectToAction("../Home");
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
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public ActionResult LoginMobileApp(Users objUsersBO)
        {

           // Users objUsersBO = new Users();
           // objUsersBO.UserName=
            UserBL objUserBL = new UserBL();
         
            return Json(objUserBL.GetUserLoginMobileApp(objUsersBO), JsonRequestBehavior.AllowGet);
        }
    }
}