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

namespace EnterpriseResourcePlanning.Controllers.GeneralSettingManagement.AppSettingManagement
{
    public class AppSettingFormController : Controller
    {
        // GET: AppSettingForm
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "AppSettingForm";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10098;
            objSecZoneGateBO.FormId = 100088; /*erp*/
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
        [HttpPost]
        public ActionResult SaveAppSetting(FormCollection collection)
        {
            AppSettingBO AppSettingBO = new AppSettingBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/AppSettingPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    AppSettingBO.AppLogo = baseUrl + "AppSettingPic/" + file.FileName;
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
                    fname = Path.Combine(Server.MapPath("~/AppSettingPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    AppSettingBO.AppFVIcon = baseUrl + "AppSettingPic/" + file.FileName;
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
            AppSettingBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            AppSettingBO.CreatedDate = System.DateTime.Now;
            AppSettingBO.AppTitle = collection["AppTitle"];
            if (collection["Status"] == null)
            {
                AppSettingBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                AppSettingBO.Status = 1;
            }
            AppSettingBL AppSettingBL = new AppSettingBL();
            AppSettingBL.SaveAppSetting(AppSettingBO);
            return RedirectToAction("Index", "AppSetting");


        }
        [HttpGet]
        public ActionResult LoadAppSetting()
        {
            AppSettingBL objAppSettingBL = new AppSettingBL();
            return Json(objAppSettingBL.LoadAppSetting(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadAppSettingFormById(string id)
        {
            AppSettingBO objAppSettingBO = new AppSettingBO();
            objAppSettingBO.Id = Convert.ToInt32(id);
            AppSettingBL objAppSettingBL = new AppSettingBL();
            return Json(objAppSettingBL.LoadAppSettingById(objAppSettingBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateAppSettingForm(FormCollection collection)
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
                    fname = Path.Combine(Server.MapPath("~/AppSettingPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    AppSettingBO.AppLogo = baseUrl + "AppSettingPic/" + file.FileName;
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
                    fname = Path.Combine(Server.MapPath("~/AppSettingPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    AppSettingBO.AppFVIcon = baseUrl + "AppSettingPic/" + file.FileName;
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
            if (collection["Status"] == null)
            {
                AppSettingBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                AppSettingBO.Status = 1;
            }
            AppSettingBL objAppSettingBL = new AppSettingBL();
            objAppSettingBL.UpdateAppSetting(AppSettingBO);
            return RedirectToAction("Index", "AppSettingForm");

        }
    }
}