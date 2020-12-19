using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ResidentbBO;
using ResidentsBL;
using CmsBL;
using CmsBO;
namespace MainWebSite.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ContentBL objContentBL = new ContentBL();
            DataTable dtCms = objContentBL.LoadHomePageLookup();
            ViewData["HomePageContent"] = dtCms;
            return View();
        }
        public ActionResult Login(string id = null)
        {
            if (id == "1")
            {
                ViewData["Error"] = "Invalid mobile number or password";
            }
            else
            {
                ViewData["Error"] = "";
            }

            return View();
        }
        public ActionResult Logout()
        {
            Session.Remove("ResidentId");
            Session.Remove("ResidentNo");
            Session.Remove("ResidentName");
            return RedirectToAction("Login", "Home");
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
        public ActionResult Register()
        {
            return View();     
        }
        public ActionResult LoginProcess(FormCollection collection)
        {
            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            ResidentRegisterBL objresidentRegisterBL = new ResidentRegisterBL();
            objResidentRegisterBO.MobileNo = collection["txtMobileNo"];
            objResidentRegisterBO.Password = collection["txtPassword"];
            DataTable dtResidentLogin = objresidentRegisterBL.ResidentLogin(objResidentRegisterBO);
            if (dtResidentLogin.Rows.Count > 0)
            {
                Session["ResidentId"] = dtResidentLogin.Rows[0]["Id"].ToString();
                Session["ResidentNo"] = dtResidentLogin.Rows[0]["ResidentNo"].ToString();
                Session["ResidentName"] = dtResidentLogin.Rows[0]["FirstName"].ToString() + " "+ dtResidentLogin.Rows[0]["LastName"].ToString();
                return RedirectToAction("Dashboard", "Resident");
            }
            else
            {
                return RedirectToAction("Login/1", "Home");
            }

        }
        [HttpPost]
        public JsonResult RegisterProcess(FormCollection collection)
        {
            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            objResidentRegisterBO.MobileNo = collection["txtMobileNo"];

          /*  String url = "https://connect.jazzcmt.com/sendsms_url.html?Username=03029500152&Password=Jazz@123&From=Business&To=" + objResidentRegisterBO.MobileNo + "&Message=" + "Your OTP is 123";
            var client = new System.Net.WebClient();
            string   response = client.DownloadString(url);*/
            ResidentRegisterBL objResidentRegisterBL = new ResidentRegisterBL();
           // int iOTP= objResidentRegisterBL.ResidentRegisterOTP(objResidentRegisterBO);
            return Json(objResidentRegisterBL.ResidentRegisterOTP(objResidentRegisterBO), JsonRequestBehavior.AllowGet);
           // return RedirectToAction("MemberProfile", "Resident");
        }
        public ActionResult MsgPage()
        {

            return View();

        }
        public ActionResult PageContent(string id)
        {
            ContentBO objContentBO = new ContentBO();
            objContentBO.Id = Convert.ToInt32(id);
            ContentBL objContentBL = new ContentBL();
           System.Data.DataTable dtContent = objContentBL.LoadContentDataTableById(objContentBO);
            ViewData["PageContent"] = dtContent;
            return View();
        }
    }
}