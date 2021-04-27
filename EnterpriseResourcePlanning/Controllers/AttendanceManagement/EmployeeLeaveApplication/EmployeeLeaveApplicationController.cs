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
namespace EnterpriseResourcePlanning.Controllers.AttendanceManagement.EmployeeLeaveApplication
{
    public class EmployeeLeaveApplicationController : Controller
    {
        // GET: EmployeeLeaveApplication
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "EmployeeLeaveApplication";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10007;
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
        public JsonResult LoadData()
        {
            EmployeeLeaveApplicationBL objEmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();

            return Json(objEmployeeLeaveApplicationBL.LoadEmployeeLeaveApplication(), JsonRequestBehavior.AllowGet);

        }
        public ActionResult AddEmployeeLeaveApplication()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10024;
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
        [HttpPost]
        public JsonResult SaveEmployeeLeaveApplication(FormCollection collection)
        {
            EmployeeLeaveApplicationBO EmployeeLeaveApplicationBO = new EmployeeLeaveApplicationBO();
            EmployeeLeaveApplicationBO.LeaveTypeId = Convert.ToInt32(collection["cmbLeaveType"]);
            EmployeeLeaveApplicationBO.LeaveTypeCode = "";
            EmployeeLeaveApplicationBO.LeaveTypeName = collection["txtLeaveType"];
            EmployeeLeaveApplicationBO.FromDate = Convert.ToDateTime(collection["txtFromDate"]); ;
            EmployeeLeaveApplicationBO.ToDate = Convert.ToDateTime(collection["txtToDate"]);
            EmployeeLeaveApplicationBO.EmployeeId = Convert.ToInt32(collection["cmbControlNumber"]);
            EmployeeLeaveApplicationBO.EmployeeCode = collection["txtControlNo"];
            EmployeeLeaveApplicationBO.EmployeeName = collection["txtEmployeeName"];
            EmployeeLeaveApplicationBO.LeaveStatus = collection["cmbLeaveFullHalf"];
            EmployeeLeaveApplicationBO.FirstSecondHalf = collection["cmbLeaveFirstSecond"];
            EmployeeLeaveApplicationBO.Status = Convert.ToInt32(collection["cmbLeaveStatus"]);
            EmployeeLeaveApplicationBO.Remarks = collection["txtRemarks"];
            EmployeeLeaveApplicationBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            EmployeeLeaveApplicationBO.CreatedDate = System.DateTime.Now;
            EmployeeLeaveApplicationBO.ModifedBy = Convert.ToInt32(Session["UserId"]); ;
            EmployeeLeaveApplicationBO.ModifedDate = System.DateTime.Now;
            EmployeeLeaveApplicationBL objEmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();

            return Json(objEmployeeLeaveApplicationBL.SaveEmployeeLeaveApplication(EmployeeLeaveApplicationBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult DeleteEmployeeLeaveApplication(string id)
        {
            EmployeeLeaveApplicationBO EmployeeLeaveApplicationBO = new EmployeeLeaveApplicationBO();
            EmployeeLeaveApplicationBO.Id = Convert.ToInt32(id);

            EmployeeLeaveApplicationBL EmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();
            return Json(EmployeeLeaveApplicationBL.DeleteEmployeeLeaveApplication(EmployeeLeaveApplicationBO), JsonRequestBehavior.AllowGet);
        }
       
        [HttpGet]
        public ActionResult EditEmployeeLeaveApplication(string id)
        {
            EmployeeLeaveApplicationBL objEmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();
            EmployeeLeaveApplicationBO EmployeeLeaveApplicationBO = new EmployeeLeaveApplicationBO();
            EmployeeLeaveApplicationBO.Id = Convert.ToInt32(id);
            DataSet ds = objEmployeeLeaveApplicationBL.LoadEmployeeLeaveApplicationById(EmployeeLeaveApplicationBO);
            ViewData["EmployeeLeaveApplication"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateEmployeeLeaveApplication(FormCollection collection)
        {
            EmployeeLeaveApplicationBO EmployeeLeaveApplicationBO = new EmployeeLeaveApplicationBO();
            EmployeeLeaveApplicationBO.Id = Convert.ToInt32(collection["hdId"]);
            EmployeeLeaveApplicationBO.LeaveTypeId = Convert.ToInt32(collection["cmbLeaveType"]);
            EmployeeLeaveApplicationBO.LeaveTypeName = collection["txtLeaveType"];
            EmployeeLeaveApplicationBO.FromDate = Convert.ToDateTime(collection["txtFromDate"]); ;
            EmployeeLeaveApplicationBO.ToDate = Convert.ToDateTime(collection["txtToDate"]);
            EmployeeLeaveApplicationBO.LeaveStatus = collection["cmbLeaveFullHalf"];
            EmployeeLeaveApplicationBO.FirstSecondHalf = collection["cmbLeaveFirstSecond"];
            EmployeeLeaveApplicationBO.Status = Convert.ToInt32(collection["cmbLeaveStatus"]);
            EmployeeLeaveApplicationBO.Remarks = collection["txtRemarks"];
            EmployeeLeaveApplicationBO.ModifedBy = Convert.ToInt32(Session["UserId"]); ;
            EmployeeLeaveApplicationBO.ModifedDate = System.DateTime.Now;

            EmployeeLeaveApplicationBL EmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();
            return Json(EmployeeLeaveApplicationBL.UpdateEmployeeLeaveApplication(EmployeeLeaveApplicationBO), JsonRequestBehavior.AllowGet);
        }

    }
   

}