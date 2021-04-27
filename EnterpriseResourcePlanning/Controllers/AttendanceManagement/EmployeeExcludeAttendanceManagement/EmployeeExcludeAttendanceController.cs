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

namespace EnterpriseResourcePlanning.Controllers.AttendanceManagement.EmployeeExcludeAttendanceManagement
{
    public class EmployeeExcludeAttendanceController : Controller
    {
        // GET: EmployeeExcludeAttendance
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "EmployeeExcludeAttendance";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);

            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 20002;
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
            EmployeeExcludeAttendanceBL objEmployeeExcludeAttendanceBL = new EmployeeExcludeAttendanceBL();
            return View(objEmployeeExcludeAttendanceBL.GetEmployeeExcludeAttendanceLookup().ToList());
        }
        [HttpGet]
        public ActionResult LoadEmployeeExcludeAttendance()
        {
            EmployeeExcludeAttendanceBL EmployeeExcludeAttendanceBL = new EmployeeExcludeAttendanceBL();
            return Json(EmployeeExcludeAttendanceBL.GetAllEmployeeExcludeAttendance(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveEmployeeExcludeAttendance(FormCollection collection)
        {
            EmployeeExcludeAttendanceBO EmployeeExcludeAttendanceBO = new EmployeeExcludeAttendanceBO();
            EmployeeExcludeAttendanceBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            if (collection["Status"] == null)
            {
                EmployeeExcludeAttendanceBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EmployeeExcludeAttendanceBO.Status = 1;
            }
            EmployeeExcludeAttendanceBO.ControlNo = collection["ControlNo"];
            EmployeeExcludeAttendanceBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            EmployeeExcludeAttendanceBO.CreatedDate = System.DateTime.Now;
            EmployeeExcludeAttendanceBL EmployeeExcludeAttendanceBL = new EmployeeExcludeAttendanceBL();
            return Json(EmployeeExcludeAttendanceBL.SaveEmployeeExcludeAttendance(EmployeeExcludeAttendanceBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult GetEmployeeExcludeAttendanceLookupbyId(int id = 0)
        {
            EmployeeBO objEmployeeBO = new EmployeeBO();
            objEmployeeBO.Id = id;
            EmployeeExcludeAttendanceBL EmployeeExcludeAttendanceBL = new EmployeeExcludeAttendanceBL();
            return Json(EmployeeExcludeAttendanceBL.GetEmployeeExcludeAttendanceLookupbyId(objEmployeeBO), JsonRequestBehavior.AllowGet);
        }

    }
}