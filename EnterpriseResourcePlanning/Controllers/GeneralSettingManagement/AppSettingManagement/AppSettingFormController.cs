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
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 100088;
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
            HttpFileCollectionBase Picturefiles = Request.Files;
            if (Picturefiles.Count > 0)
            {
                HttpPostedFileBase file = Picturefiles[2];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/AppSettingPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    AppSettingBO.CopyRights = baseUrl + "AppSettingPic/" + file.FileName;
                }
                else
                {
                    AppSettingBO.CopyRights = "NoUpdate";
                }
            }
            else
            {
                AppSettingBO.CopyRights = "NoUpdate";
            }


            AppSettingBO.CreatedBy = Convert.ToInt32(Session["ResidentId"]);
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
    }
}