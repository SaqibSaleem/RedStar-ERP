using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using GeneralSettingBO;
using GeneralSettingBL;
using System.IO;
using System.Web.Http.Cors;
namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class AppHeaderSliderImageController : Controller
    {
        // GET: AppHeaderSliderImage
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10141;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();

                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }


            return View();
        }
        [HttpGet]
        public ActionResult LoadAppSliderImage()
        {
            AppHeaderSliderImageBL AppHeaderSliderImageBL = new AppHeaderSliderImageBL();
            return Json(AppHeaderSliderImageBL.GetAllAppHeaderSliderImage(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadAppSliderImageById(string id)
        {
            AppHeaderSliderImageBO AppHeaderSliderImageBO = new AppHeaderSliderImageBO();
            AppHeaderSliderImageBO.Id = Convert.ToInt32(id);
            AppHeaderSliderImageBL AppHeaderSliderImageBL = new AppHeaderSliderImageBL();
            return Json(AppHeaderSliderImageBL.GetAppHeaderSliderImageById(AppHeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteAppSliderImage(string id)
        {
            AppHeaderSliderImageBO AppHeaderSliderImageBO = new AppHeaderSliderImageBO();
            AppHeaderSliderImageBO.Id = Convert.ToInt32(id);
            AppHeaderSliderImageBL AppHeaderSliderImageBL = new AppHeaderSliderImageBL();
            return Json(AppHeaderSliderImageBL.DeleteAppHeaderSliderImage(AppHeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveAppSliderImage(FormCollection collection)
        {
            AppHeaderSliderImageBO AppHeaderSliderImageBO = new AppHeaderSliderImageBO();
            AppHeaderSliderImageBO.Name = collection["Name"];
            AppHeaderSliderImageBO.TextOne = collection["TextOne"];
            AppHeaderSliderImageBO.TextTwo = collection["TextTwo"];
            AppHeaderSliderImageBO.TextThree = collection["TextThree"];
            AppHeaderSliderImageBO.Color1 = collection["Color1"];
            AppHeaderSliderImageBO.Color2 = collection["Color2"];
            AppHeaderSliderImageBO.Color3 = collection["Color3"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/AppHeaderSliderPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    AppHeaderSliderImageBO.ImagePath = baseUrl + "AppHeaderSliderPic/" + file.FileName;
                }
                else
                {
                    AppHeaderSliderImageBO.ImagePath = "NoUpdate";
                }
            }
            else
            {
                AppHeaderSliderImageBO.ImagePath = "NoUpdate";
            }
            AppHeaderSliderImageBO.Title = collection["Title"];
            if (collection["Status"] == null)
            {
                AppHeaderSliderImageBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                AppHeaderSliderImageBO.Status = 1;
            }
            AppHeaderSliderImageBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            AppHeaderSliderImageBO.CreatedDate = System.DateTime.Now;

            AppHeaderSliderImageBL AppHeaderSliderImageBL = new AppHeaderSliderImageBL();
            return Json(AppHeaderSliderImageBL.SaveAppHeaderSliderImage(AppHeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateAppSliderImage(FormCollection collection)
        {
            AppHeaderSliderImageBO AppHeaderSliderImageBO = new AppHeaderSliderImageBO();
            AppHeaderSliderImageBO.Id = Convert.ToInt32(collection["hdId"]);
            AppHeaderSliderImageBO.Name = collection["Name"];
            AppHeaderSliderImageBO.TextOne = collection["TextOne"];
            AppHeaderSliderImageBO.TextTwo = collection["TextTwo"];
            AppHeaderSliderImageBO.TextThree = collection["TextThree"];
            AppHeaderSliderImageBO.Color1 = collection["Color1"];
            AppHeaderSliderImageBO.Color2 = collection["Color2"];
            AppHeaderSliderImageBO.Color3 = collection["Color3"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/AppHeaderSliderPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    AppHeaderSliderImageBO.ImagePath = baseUrl + "AppHeaderSliderPic/" + file.FileName;
                }
                else
                {
                    AppHeaderSliderImageBO.ImagePath = "NoUpdate";
                }
            }
            else
            {
                AppHeaderSliderImageBO.ImagePath = "NoUpdate";
            }
            AppHeaderSliderImageBO.Title = collection["Title"];
            if (collection["Status"] == null)
            {
                AppHeaderSliderImageBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                AppHeaderSliderImageBO.Status = 1;
            }
            AppHeaderSliderImageBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            AppHeaderSliderImageBO.ModifiedDate = System.DateTime.Now;

            AppHeaderSliderImageBL AppHeaderSliderImageBL = new AppHeaderSliderImageBL();
            return Json(AppHeaderSliderImageBL.UpdateAppHeaderSliderImage(AppHeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        // For Mobile Application
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public ActionResult LoadSliderImageForMobileApp()
        {
            AppHeaderSliderImageBL AppHeaderSliderImageBL = new AppHeaderSliderImageBL();
            return Json(AppHeaderSliderImageBL.GetAllAppHeaderSliderImage(), JsonRequestBehavior.AllowGet);
        }
    }
}