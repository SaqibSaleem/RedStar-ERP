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
namespace EnterpriseResourcePlanning.Controllers.AttendanceManagement.AttendanceDashboard
{
    public class AttendanceDashboardController : Controller
    {
        // GET: AttendanceDashboard
        public ActionResult Index(FormCollection collection)
        {
          

            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "AttendanceDashboard";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);

            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10114;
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
            EmployeeAttendanceBL onjEmployeeAttendanceBL = new EmployeeAttendanceBL();
            string sStartDate = "";
            if (collection["txtStartDate"] == null || collection["txtStartDate"]=="")
            {
                sStartDate = System.DateTime.Now.ToShortDateString();
            }
            else
            {
                sStartDate = collection["txtStartDate"];
            }
            string sEndDate = "";
            if (collection["txtEndDate"] == null || collection["txtEndDate"] =="")
            {
                sEndDate = System.DateTime.Now.ToShortDateString();
            }
            else
            {
                sEndDate = collection["txtEndDate"];
            }
            ViewData["StartDate"] = sStartDate;
            ViewData["EndDate"] = sEndDate;
            return View(onjEmployeeAttendanceBL.GetAttendanceDashbard(Convert.ToDateTime(sStartDate), Convert.ToDateTime(sEndDate)).ToList());
          
          
        }
        public ActionResult AttendanceDashboardList(string sStartDate,string sEndDate,string k)
        {

            EmployeeAttendanceBL onjEmployeeAttendanceBL = new EmployeeAttendanceBL();
            
            if (sStartDate == null || sStartDate == "")
            {
                sStartDate = System.DateTime.Now.ToShortDateString();
            }
            
          
            if (sEndDate == null || sEndDate == "")
            {
                sEndDate = System.DateTime.Now.ToShortDateString();
            }
          

            return View(onjEmployeeAttendanceBL.GetAttendanceDashbardList(Convert.ToDateTime(sStartDate), Convert.ToDateTime(sEndDate), k).ToList());
        }
    }
}