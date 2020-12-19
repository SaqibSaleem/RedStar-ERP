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
using GeneralSettingBL;
using GeneralSettingBO;
namespace EnterpriseResourcePlanning.Controllers.AttendanceManagement.EmployeeTourManagement
{
    public class EmployeeTourController : Controller
    {
        // GET: EmployeeTour
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10009;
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
            EmployeeLeaveApplicationBL objEmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();
            DataSet dsLeaveApplicationLookup = objEmployeeLeaveApplicationBL.LoadLeaveApplicationLookup();


            ViewData["LeaveApplicationLookup"] = dsLeaveApplicationLookup;

            
            return View();

           
        }
    }
}