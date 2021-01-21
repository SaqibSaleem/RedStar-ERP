using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using HrisBL;
using HrisBO;
namespace EnterpriseResourcePlanning.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {

            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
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
            return View();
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
        public ActionResult AttendenceMobile()
        {
            return View();
        }
        public ActionResult AttendanceDetail(string id,string sDate)
        {
            ViewBag.Status = id;
            ViewBag.sDate = sDate;
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            DataSet dsEmployee = objEmployeeAttendanceBL.LoadEmployee();
            ViewData["EmployeeInfo"] = dsEmployee;
            return View();
        }
    }
}