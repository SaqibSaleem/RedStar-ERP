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
namespace EnterpriseResourcePlanning.Controllers.AttendanceManagement.EmployeeShortLeave
{
    public class EmployeeShortLeaveController : Controller
    {
        // GET: EmployeeShortLeave
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10008;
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
            ViewData["leftmenuDashboard"] = "";
            ViewData["leftmenuAttendance"] = "active";
            ViewData["leftmenuAttendanceOpen"] = "menu-open";
            ViewData["leftmenuHRIS"] = "";
            ViewData["leftmenuHRISOpen"] = "";
            ViewData["leftmenuPAYROLL"] = "";
            ViewData["leftmenuLOAN"] = "";
            ViewData["leftmenuINVENTORY"] = "";
            ViewData["leftmenuCosting"] = "";
            ViewData["leftmenuVisitor"] = "";
            ViewData["leftmenuSecurity"] = "";

            ViewData["leftmenuHRISDep"] = "";
            ViewData["leftmenuAttLeaveType"] = "";
            ViewData["leftmenuAttShift"] = "";
            ViewData["leftmenuAttHoliday"] = "";
            ViewData["leftmenuAttLeaveApplication"] = "";
            ViewData["leftmenuAttShortLeave"] = "active";
            ViewData["leftmenuAttTourApp"] = "";
            ViewData["leftmenuAttEmployeeShift"] = "";
            ViewData["leftmenuAttEmployeeAttendance"] = "";

            return View();
           
        }
        public JsonResult LoadData()
        {
            EmployeeShortLeaveBL objEmployeeShortLeaveBL = new EmployeeShortLeaveBL();
            return Json(objEmployeeShortLeaveBL.LoadEmployeeShortLeaveApplication(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult SaveEmployeeShortLeaveApplication(FormCollection collection)
        {
            EmployeeShortLeaveBO objEmployeeShortLeaveBO = new EmployeeShortLeaveBO();
            objEmployeeShortLeaveBO.EmployeeIdId = Convert.ToInt32(collection["cmbControlNumber"]);
            objEmployeeShortLeaveBO.ShortLeaveDate = Convert.ToDateTime(collection["txtShortLeaveDate"]);
            objEmployeeShortLeaveBO.ShortLeaveStartTime = Convert.ToDateTime(collection["txtStartTime"]);
            objEmployeeShortLeaveBO.ShorLeaveEndTime = Convert.ToDateTime(collection["txtEndTime"]);
            objEmployeeShortLeaveBO.ShortLeaveStatus = collection["cmbLeaveStatus"];
            objEmployeeShortLeaveBO.Remarks = collection["txtRemarks"];
            objEmployeeShortLeaveBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeShortLeaveBO.CreatedDate = System.DateTime.Now;
            objEmployeeShortLeaveBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeShortLeaveBO.ModifiedDate = System.DateTime.Now;
            EmployeeShortLeaveBL objEmployeeShortLeaveBL = new EmployeeShortLeaveBL();
       
            return Json(objEmployeeShortLeaveBL.SaveEmployeeShortLeaveApplication(objEmployeeShortLeaveBO), JsonRequestBehavior.AllowGet);

        }
    }
    

}