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
        [HttpPost]
        public JsonResult SaveEmployeeLeaveApplication(FormCollection collection)
        {
            EmployeeLeaveApplicationBO objEmployeeLeaveApplicationBO = new EmployeeLeaveApplicationBO();
            objEmployeeLeaveApplicationBO.LeaveTypeId = Convert.ToInt32(collection["cmbLeaveType"]);
            objEmployeeLeaveApplicationBO.LeaveTypeCode = "";
            objEmployeeLeaveApplicationBO.LeaveTypeName = collection["txtLeaveType"];
            objEmployeeLeaveApplicationBO.FromDate = Convert.ToDateTime(collection["txtFromDate"]); ;
            objEmployeeLeaveApplicationBO.ToDate = Convert.ToDateTime(collection["txtToDate"]);
            objEmployeeLeaveApplicationBO.EmployeeId = Convert.ToInt32(collection["cmbControlNumber"]);
            objEmployeeLeaveApplicationBO.EmployeeCode = collection["txtControlNo"];
            objEmployeeLeaveApplicationBO.EmployeeName = collection["txtEmployeeName"];
            objEmployeeLeaveApplicationBO.LeaveStatus = collection["cmbLeaveFullHalf"];
            objEmployeeLeaveApplicationBO.FirstSecondHalf = collection["cmbLeaveFirstSecond"];
            objEmployeeLeaveApplicationBO.Status = Convert.ToInt32(collection["cmbLeaveStatus"]);
            objEmployeeLeaveApplicationBO.Remarks = collection["txtRemarks"];
            objEmployeeLeaveApplicationBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeLeaveApplicationBO.CreatedDate = System.DateTime.Now;
            objEmployeeLeaveApplicationBO.ModifedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeLeaveApplicationBO.ModifedDate = System.DateTime.Now;
            EmployeeLeaveApplicationBL objEmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();

            return Json(objEmployeeLeaveApplicationBL.SaveEmployeeLeaveApplication(objEmployeeLeaveApplicationBO), JsonRequestBehavior.AllowGet);

        }
    }
   

}