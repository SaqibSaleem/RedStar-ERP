using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;

namespace EnterpriseResourcePlanning.Controllers.ReportMAnagement
{
    public class AllReportsController : Controller
    {
        // GET:  AllReports
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10142;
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
            ModuleBL objModuleBL = new ModuleBL();
            return View(objModuleBL.GetModuleForReport().ToList());
        }
        public ActionResult FormsById(int id=0)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10142;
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
            //SecZoneGateBL SecZoneGateBL = new SecZoneGateBL();
            //DataTable dt = SecZoneGateBL.LoadActiveAppSetting();
            //ViewData["AppSetting"] = dt;
            //ViewData["UserName"] = Session["UserName"].ToString();
            ModuleBO objModuleBO = new ModuleBO();
            objModuleBO.Id = id;
            ModuleBL objModuleBL = new ModuleBL();
            return View(objModuleBL.GetFormsFromModule(objModuleBO).ToList());
        }
    }
}