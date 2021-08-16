using InventoryBL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryBO;
using CmsBL;
using CmsBO;
using System.IO;
using System.Web.SessionState;

namespace EComApplicationSuperMax.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            UserBL objUserBL = new UserBL();
            DataSet ds = objUserBL.LoadECommActiveAppSetting();
            ViewData["FooterCat"] = ds;
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0]["Status"].ToString() == "1")
                {
                    Session["ECommWebLogo"] = ds.Tables[0].Rows[0]["AppLogo"].ToString();
                    Session["ECommWebTitle"] = ds.Tables[0].Rows[0]["AppTitle"].ToString();
                    Session["ECommCopyRight"] = ds.Tables[0].Rows[0]["CopyRights"].ToString();
                    Session["ECommSlider"] = ds.Tables[1].Rows[0]["ImagePath"].ToString();
                    Session["FaceBook"] = ds.Tables[0].Rows[0]["FaceBook"].ToString();
                    Session["Instagram"] = ds.Tables[0].Rows[0]["Instagram"].ToString();
                    Session["Twitter"] = ds.Tables[0].Rows[0]["Twitter"].ToString();
                    Session["Address"] = ds.Tables[0].Rows[0]["Address"].ToString();
                    Session["Phone"] = ds.Tables[0].Rows[0]["Phone"].ToString();
                    Session["EmailAddress"] = ds.Tables[0].Rows[0]["EmailAddress"].ToString();
                    Session["Timing"] = ds.Tables[0].Rows[0]["Timing"].ToString();
                    Session["OrderNo"] =ds.Tables[3].Rows[0]["OrderNo"].ToString();

                }
                
            }
            else
            {
                Session["ECommWebLogo"] = "";
                Session["ECommWebTitle"] = "";
                Session["ECommCopyRight"] = "";
                Session["ECommSlider"] = "";
            }
            if (Session["User"] == null)
            {
                //  HttpSessionState sessionValue = HttpContext.Current.Session;
                Session["User"] = HttpContext.Session.SessionID; /*DateTime.Now.ToString("yyMMddHHmmssffff");*/
            }
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet dsa = objECommInventoryBL.LoadIndexLookup();
            ViewData["Index"] = dsa;
            return View();
            
        }
        public ActionResult SuperMax()
        {
            UserBL objUserBL = new UserBL();
            DataSet ds = objUserBL.LoadECommActiveAppSetting();
            ViewData["FooterCat"] = ds;
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0]["Status"].ToString() == "1")
                {
                    Session["ECommWebLogo"] = ds.Tables[0].Rows[0]["AppLogo"].ToString();
                    Session["ECommWebTitle"] = ds.Tables[0].Rows[0]["AppTitle"].ToString();
                    Session["ECommCopyRight"] = ds.Tables[0].Rows[0]["CopyRights"].ToString();
                    Session["ECommSlider"] = "";// ds.Tables[1].Rows[0]["ImagePath"].ToString();
                    Session["FaceBook"] = ds.Tables[0].Rows[0]["FaceBook"].ToString();
                    Session["Instagram"] = ds.Tables[0].Rows[0]["Instagram"].ToString();
                    Session["Twitter"] = ds.Tables[0].Rows[0]["Twitter"].ToString();
                    Session["Address"] = ds.Tables[0].Rows[0]["Address"].ToString();
                    Session["Phone"] = ds.Tables[0].Rows[0]["Phone"].ToString();
                    Session["EmailAddress"] = ds.Tables[0].Rows[0]["EmailAddress"].ToString();
                    Session["Timing"] = ds.Tables[0].Rows[0]["Timing"].ToString();
                    Session["OrderNo"] = ds.Tables[3].Rows[0]["OrderNo"].ToString();

                }

            }
            else
            {
                Session["ECommWebLogo"] = "";
                Session["ECommWebTitle"] = "";
                Session["ECommCopyRight"] = "";
                Session["ECommSlider"] = "";
            }
            if (Session["User"] == null)
            {
                //  HttpSessionState sessionValue = HttpContext.Current.Session;
                Session["User"] = HttpContext.Session.SessionID; /*DateTime.Now.ToString("yyMMddHHmmssffff");*/
            }
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet dsa = objECommInventoryBL.LoadIndexLookup();
            ViewData["Index"] = dsa;
            return View();

        }
        public ActionResult RedStar()
        {
            UserBL objUserBL = new UserBL();
            DataSet ds = objUserBL.LoadECommActiveAppSetting();
            ViewData["FooterCat"] = ds;
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0]["Status"].ToString() == "1")
                {
                    Session["ECommWebLogo"] = ds.Tables[0].Rows[0]["AppLogo"].ToString();
                    Session["ECommWebTitle"] = ds.Tables[0].Rows[0]["AppTitle"].ToString();
                    Session["ECommCopyRight"] = ds.Tables[0].Rows[0]["CopyRights"].ToString();
                    Session["ECommSlider"] = ds.Tables[1].Rows[0]["ImagePath"].ToString();
                    Session["FaceBook"] = ds.Tables[0].Rows[0]["FaceBook"].ToString();
                    Session["Instagram"] = ds.Tables[0].Rows[0]["Instagram"].ToString();
                    Session["Twitter"] = ds.Tables[0].Rows[0]["Twitter"].ToString();
                    Session["Address"] = ds.Tables[0].Rows[0]["Address"].ToString();
                    Session["Phone"] = ds.Tables[0].Rows[0]["Phone"].ToString();
                    Session["EmailAddress"] = ds.Tables[0].Rows[0]["EmailAddress"].ToString();
                    Session["Timing"] = ds.Tables[0].Rows[0]["Timing"].ToString();
                    Session["OrderNo"] = ds.Tables[3].Rows[0]["OrderNo"].ToString();

                }

            }
            else
            {
                Session["ECommWebLogo"] = "";
                Session["ECommWebTitle"] = "";
                Session["ECommCopyRight"] = "";
                Session["ECommSlider"] = "";
            }
            if (Session["User"] == null)
            {
                //  HttpSessionState sessionValue = HttpContext.Current.Session;
                Session["User"] = HttpContext.Session.SessionID; /*DateTime.Now.ToString("yyMMddHHmmssffff");*/
            }
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet dsa = objECommInventoryBL.LoadIndexLookup();
            ViewData["Index"] = dsa;
            return View();

        }
        public ActionResult FarazMart()
        {
            UserBL objUserBL = new UserBL();
            DataSet ds = objUserBL.LoadECommActiveAppSetting();
            ViewData["FooterCat"] = ds;
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0]["Status"].ToString() == "1")
                {
                    Session["ECommWebLogo"] = ds.Tables[0].Rows[0]["AppLogo"].ToString();
                    Session["ECommWebTitle"] = ds.Tables[0].Rows[0]["AppTitle"].ToString();
                    Session["ECommCopyRight"] = ds.Tables[0].Rows[0]["CopyRights"].ToString();
                    Session["ECommSlider"] = ds.Tables[1].Rows[0]["ImagePath"].ToString();
                    Session["FaceBook"] = ds.Tables[0].Rows[0]["FaceBook"].ToString();
                    Session["Instagram"] = ds.Tables[0].Rows[0]["Instagram"].ToString();
                    Session["Twitter"] = ds.Tables[0].Rows[0]["Twitter"].ToString();
                    Session["Address"] = ds.Tables[0].Rows[0]["Address"].ToString();
                    Session["Phone"] = ds.Tables[0].Rows[0]["Phone"].ToString();
                    Session["EmailAddress"] = ds.Tables[0].Rows[0]["EmailAddress"].ToString();
                    Session["Timing"] = ds.Tables[0].Rows[0]["Timing"].ToString();
                    Session["OrderNo"] = ds.Tables[3].Rows[0]["OrderNo"].ToString();

                }

            }
            else
            {
                Session["ECommWebLogo"] = "";
                Session["ECommWebTitle"] = "";
                Session["ECommCopyRight"] = "";
                Session["ECommSlider"] = "";
            }
            if (Session["User"] == null)
            {
                //  HttpSessionState sessionValue = HttpContext.Current.Session;
                Session["User"] = HttpContext.Session.SessionID; /*DateTime.Now.ToString("yyMMddHHmmssffff");*/
            }
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet dsa = objECommInventoryBL.LoadIndexLookup();
            ViewData["Index"] = dsa;
            return View();

        }
        public ActionResult FashionOnHai()
        {
            UserBL objUserBL = new UserBL();
            DataSet ds = objUserBL.LoadECommActiveAppSetting();
            ViewData["FooterCat"] = ds;
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0]["Status"].ToString() == "1")
                {
                    Session["ECommWebLogo"] = ds.Tables[0].Rows[0]["AppLogo"].ToString();
                    Session["ECommWebTitle"] = ds.Tables[0].Rows[0]["AppTitle"].ToString();
                    Session["ECommCopyRight"] = ds.Tables[0].Rows[0]["CopyRights"].ToString();
                    Session["ECommSlider"] = ds.Tables[1].Rows[0]["ImagePath"].ToString();
                    Session["FaceBook"] = ds.Tables[0].Rows[0]["FaceBook"].ToString();
                    Session["Instagram"] = ds.Tables[0].Rows[0]["Instagram"].ToString();
                    Session["Twitter"] = ds.Tables[0].Rows[0]["Twitter"].ToString();
                    Session["Address"] = ds.Tables[0].Rows[0]["Address"].ToString();
                    Session["Phone"] = ds.Tables[0].Rows[0]["Phone"].ToString();
                    Session["EmailAddress"] = ds.Tables[0].Rows[0]["EmailAddress"].ToString();
                    Session["Timing"] = ds.Tables[0].Rows[0]["Timing"].ToString();
                    Session["OrderNo"] = ds.Tables[3].Rows[0]["OrderNo"].ToString();

                }

            }
            else
            {
                Session["ECommWebLogo"] = "";
                Session["ECommWebTitle"] = "";
                Session["ECommCopyRight"] = "";
                Session["ECommSlider"] = "";
            }
            if (Session["User"] == null)
            {
                //  HttpSessionState sessionValue = HttpContext.Current.Session;
                Session["User"] = HttpContext.Session.SessionID; /*DateTime.Now.ToString("yyMMddHHmmssffff");*/
            }
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet dsa = objECommInventoryBL.LoadIndexLookup();
            ViewData["Index"] = dsa;
            return View();

        }
        public ActionResult About()
        {
            ECommContentBL objECommContentBL = new ECommContentBL();
            DataSet ds = objECommContentBL.LoadECommContentLookupAboutUs();
            ViewData["AboutUsContent"] = ds;
            return View();
        }
        public ActionResult PageContent(string id = null)
        {
            ECommContentBL objECommContentBL = new ECommContentBL();
            ECommContentBO objECommContentBO = new ECommContentBO();
            objECommContentBO.Id = Convert.ToInt32(id);
            DataTable dt = objECommContentBL.LoadWebECommContentById(objECommContentBO);
            ViewData["AboutUsContent"] = dt;
            return View();
        }
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Register(string id = null)
        {
            if (id == "1")
            {
                ViewData["Error"] = "Invalid Email or password";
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
        [HttpPost]
        public ActionResult SaveUser(FormCollection collection)
        {
            UserBO objUserBO = new UserBO();
            objUserBO.FirstName = collection["FirstName"];
            objUserBO.LastName = collection["LastName"];
            objUserBO.EmailAddress = collection["EmailAddress"];
            objUserBO.MobileNo = collection["MobileNo"];
            objUserBO.Password = collection["Password"];
            objUserBO.ProfilePicture = "Url";
            objUserBO.Role = 1;
            objUserBO.Status = 1;
            objUserBO.CreatedBy = 1;
            objUserBO.CreatedDate = System.DateTime.Now;
            UserBL objUserBL = new UserBL();
            objUserBL.SaveUser(objUserBO);
            return RedirectToAction("Index", "Home");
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
            objUserBO.EmailAddress = collection["EmailAddress1"];
            objUserBO.Password = collection["Password"];
            DataTable dtUserLogin = objUserBL.UserLogin(objUserBO);
            if (dtUserLogin.Rows.Count > 0)
            {
                if (dtUserLogin.Rows[0]["Status"].ToString() == "1")
                {
                    Session["UserId"] = dtUserLogin.Rows[0]["Id"].ToString();
                    Session["Name"] = dtUserLogin.Rows[0]["FirstName"].ToString();
                    

                    HttpCookie cookie;
                    cookie = Request.Cookies["StoredURLFromLastSession"];
                    if (cookie == null)
                    {
                        return RedirectToAction("Index", "Product");
                    }
                    else
                    {
                        ViewData["UserName"] = Session["Name"].ToString();
                        String StoredURLFromLastSession = cookie["LastVisitedPage"];
                        return RedirectToAction("../" + StoredURLFromLastSession);
                        

                    }
                }
                else if (dtUserLogin.Rows[0]["Status"].ToString() == "3")
                {
                    return RedirectToAction("Login/3", "Home");
                }
                else
                {
                    return RedirectToAction("Register/1", "Home");
                }
            }
            else
            {
                return RedirectToAction("Register/1", "Home");
            }
            

        }
        [HttpPost]
        public ActionResult UpdateUser(FormCollection collection)
        {
            UserBO objUserBO = new UserBO();
            objUserBO.Id = Convert.ToInt32(collection["hdId"]);
            objUserBO.FirstName = collection["FirstName"];
            objUserBO.LastName = collection["LastName"];
            objUserBO.EmailAddress = collection["EmailAddress"];
            objUserBO.MobileNo = collection["MobileNo"];
            objUserBO.Password = collection["Password"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/UserProfilePicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    objUserBO.ProfilePicture = baseUrl + "UserProfilePicture/" + file.FileName;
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
            objUserBO.Role = 1;
            objUserBO.Status = 1;
            objUserBO.ModifiedBy =Convert.ToInt32(Session["UserId"]);
            objUserBO.ModifiedDate = System.DateTime.Now;
            UserBL objUserBL = new UserBL();
            objUserBL.UpdateUser(objUserBO);
            return RedirectToAction("Index", "Home");
        }
        public ActionResult UpdateUserView(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../Home/Register");
            }
            UserBO objUserBO = new UserBO();
            objUserBO.Id = Convert.ToInt32(id);
            UserBL objUserBL = new UserBL();
            DataSet ds = objUserBL.LoadUserById(objUserBO);
            ViewData["User"] = ds;
            return View();
        }
        // Contact Us Page Message
        public ActionResult AddContactMessage(FormCollection collection)
        {
            ContactMessageBO objContactMessageBO = new ContactMessageBO();
            objContactMessageBO.EmailAddress = collection["EmailAddress"];
            objContactMessageBO.Name = collection["Name"];
            objContactMessageBO.Subject = collection["Subject"];
            objContactMessageBO.Message = collection["Message"];
            objContactMessageBO.Status = 1;
            objContactMessageBO.CreatedDate = System.DateTime.Now;
            ContactMessageBL objContactMessageBL = new ContactMessageBL();
            return Json(objContactMessageBL.SaveContactMessage(objContactMessageBO), JsonRequestBehavior.AllowGet);

        }
        

    }
}