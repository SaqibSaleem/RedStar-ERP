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
            //   ContentBL objContentBL = new ContentBL();
            //  DataTable dtCms = objContentBL.LoadHomePageLookup();
            // ViewData["HomePageContent"] = dtCms;
            // return View();
            return RedirectToAction("UnderConstruction");
        }
        public ActionResult UnderConstruction()
        {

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
                if (dtResidentLogin.Rows[0]["Status"].ToString() == "1")
                {
                    Session["ResidentId"] = dtResidentLogin.Rows[0]["Id"].ToString();
                    Session["ResidentNo"] = dtResidentLogin.Rows[0]["ResidentNo"].ToString();
                    Session["ResidentName"] = dtResidentLogin.Rows[0]["FirstName"].ToString() + " " + dtResidentLogin.Rows[0]["LastName"].ToString();
                    return RedirectToAction("Dashboard", "Resident");
                }
                else if (dtResidentLogin.Rows[0]["Status"].ToString() == "3")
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
        [HttpPost]
        public JsonResult RegisterProcess(FormCollection collection)
        {

            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            objResidentRegisterBO.MobileNo = collection["txtMobileNo"];
           
            ResidentRegisterBL objResidentRegisterBL = new ResidentRegisterBL();
          
            // int iOTP= objResidentRegisterBL.ResidentRegisterOTP(objResidentRegisterBO);
            DataTable dtResult = objResidentRegisterBL.ResidentRegisterDTOTP(objResidentRegisterBO);
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
            string Msg = "";
            if (dtResult.Rows.Count > 0)
            {
                lst.Add(new ResidentRegisterBO
                {
                    Id = Convert.ToInt32(dtResult.Rows[0]["Id"].ToString()),
                    OTP = Convert.ToInt32(dtResult.Rows[0]["ResOTP"].ToString()),
                    EmailAddress = dtResult.Rows[0]["EmailAddress"].ToString(),
                    FirstName = dtResult.Rows[0]["FirstName"].ToString(),
                    LastName = dtResult.Rows[0]["LastName"].ToString(),

                
            });
                //Msg = "Your OTP for Portal registration is "+ dtResult.Rows[0]["ResOTP"].ToString() + ". Askari V, Lahore";
                Msg = "Your PIN for Portal registration is " + dtResult.Rows[0]["ResOTP"].ToString() + " Askari V, Lahore";
                // String url = "https://sms.lrt.com.pk/api/sms-single-or-bulk-api.php?username=FruitOye&password=FruitOye&sender=FruitOye&phone=923244492569&type=English&message=" + Msg;

                /*  String url = "https://connect.jazzcmt.com/sendsms_url.html?Username=03029500152&Password=Jazz@123&From=Business&To=" + objResidentRegisterBO.MobileNo + "&Message=" + "Your OTP is 123";*/
              //  String url = "https://login.brandedsms.me/sms/api?action=send-sms&api_key=ZmVMcW5lZ0phYz1kY2xPaWluc0I=&to=" + objResidentRegisterBO.MobileNo + "&from=SMS%20Alert&sms=" + Msg;
                //String url = "https://login.brandedsms.me/New/sms/api?action=send-sms&api_key=ZmVMcW5lZ0phYz1kY2xPaWluc0I=&to=923244492569&from=SMSAlert&sms="+ Msg;
              // var client = new System.Net.WebClient();
              //  string response = client.DownloadString(url);
            }
            else
            {
                lst.Add(new ResidentRegisterBO
                {
                    Id = 0,
                    OTP = 0,
                });
            }
            return Json(lst, JsonRequestBehavior.AllowGet);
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
        // FAQ
        public ActionResult FAQ()
        {
            FaqBL objFaqBL = new FaqBL();
            DataTable dt = objFaqBL.LoadFAQLookup();
            ViewData["FAQ"] = dt;
            return View();
        }
    }
}