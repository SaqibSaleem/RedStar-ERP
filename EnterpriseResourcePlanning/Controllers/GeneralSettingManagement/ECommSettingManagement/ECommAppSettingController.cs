using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using GeneralSettingBL;
using GeneralSettingBO;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.GeneralSettingManagement.ECommSettingManagement
{
    public class ECommAppSettingController : Controller
    {
        // GET: ECommAppSetting
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ECommAppSetting";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10106;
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
        public ActionResult LoadECommAppSetting()
        {
            EcommAppSettingBL objEcommAppSettingBL = new EcommAppSettingBL();
            return Json(objEcommAppSettingBL.LoadECommAppSetting(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadECommAppSettingFormById(string id)
        {
            AppSettingBO objAppSettingBO = new AppSettingBO();
            objAppSettingBO.Id = Convert.ToInt32(id);
            EcommAppSettingBL objEcommAppSettingBL = new EcommAppSettingBL();
            return Json(objEcommAppSettingBL.LoadECommAppSettingById(objAppSettingBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateECommAppSetting(FormCollection collection)
        {
            AppSettingBO AppSettingBO = new AppSettingBO();
            AppSettingBO.Id = Convert.ToInt32(collection["hdId"]);
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/ECommAppSettingPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    AppSettingBO.AppLogo = baseUrl + "ECommAppSettingPic/" + file.FileName;
                }
                else
                {
                    AppSettingBO.AppLogo = "NoUpdate";
                }
            }
            else
            {
                AppSettingBO.AppLogo = "NoUpdate";
            }
            HttpFileCollectionBase backfiles = Request.Files;
            if (backfiles.Count > 0)
            {
                HttpPostedFileBase file = backfiles[1];
                if (file.ContentLength > 0)
                {

                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/ECommAppSettingPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    AppSettingBO.AppFVIcon = baseUrl + "ECommAppSettingPic/" + file.FileName;
                }
                else
                {
                    AppSettingBO.AppFVIcon = "NoUpdate";
                }
            }
            else
            {
                AppSettingBO.AppFVIcon = "NoUpdate";
            }


            AppSettingBO.CopyRights = collection["CopyRights"];
            AppSettingBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            AppSettingBO.ModifiedDate = System.DateTime.Now;
            AppSettingBO.AppTitle = collection["AppTitle"];
            AppSettingBO.FaceBook = collection["FaceBook"];
            AppSettingBO.Instagram = collection["Instagram"];
            AppSettingBO.Twitter = collection["Twitter"];
            AppSettingBO.Address= collection["Address"];
            AppSettingBO.Phone = collection["PhoneNo"];
            AppSettingBO.EmailAddress = collection["EmailAddress"];
            AppSettingBO.Timing = collection["StoreTiming"];
            AppSettingBO.WhatsApp = collection["WhatsApp"];
            if (collection["Status"] == null)
            {
                AppSettingBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                AppSettingBO.Status = 1;
            }
            EcommAppSettingBL objEcommAppSettingBL = new EcommAppSettingBL();
            objEcommAppSettingBL.UpdateECommAppSetting(AppSettingBO);
            return RedirectToAction("Index", "ECommAppSetting");

        }
    }
}