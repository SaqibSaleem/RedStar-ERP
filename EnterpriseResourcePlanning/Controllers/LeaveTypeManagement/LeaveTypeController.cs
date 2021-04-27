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
namespace EnterpriseResourcePlanning.Controllers.LeaveTypeManagement
{
    public class LeaveTypeController : Controller
    {
        // GET: LeaveType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "LeaveType";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId =Convert.ToInt32( Session["ZoneId"]);
            objSecZoneGateBO.FormId = 2;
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
        public JsonResult LoadData()
        {
            LeaveTypeBL objLeaveTypeBL = new LeaveTypeBL();
            return Json(objLeaveTypeBL.LoadLeaveType(), JsonRequestBehavior.AllowGet);
            
        }
        [HttpPost]
        public JsonResult SaveLeaveType(FormCollection collection)
        {
            LeaveType leaveType = new LeaveType();
            leaveType.Code = collection["Code"];
            leaveType.Name = collection["Name"];
            leaveType.Description = collection["Description"];
            if (collection["chkSalDeduction"] == null)
            {
                leaveType.SalDeduction = 0;
            }
            else if (collection["chkSalDeduction"].ToString() == "on")
            {
                leaveType.SalDeduction = 1;
            }
            if (collection["Status"] == null)
            {
                leaveType.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                leaveType.Status = 1;
            }
            leaveType.CreatedBy = Convert.ToInt32(Session["UserId"]); 
            leaveType.CreatedDate = System.DateTime.Now;
            leaveType.ModifiedBy = Convert.ToInt32(Session["UserId"]); 
            leaveType.ModifiedDate = System.DateTime.Now;
            LeaveTypeBL objLeaveTypeBL = new LeaveTypeBL();
            

            return Json(objLeaveTypeBL.SaveLeaveType(leaveType), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult DeleteLeaveType(string id)
        {

            LeaveType objLeaveType = new LeaveType();
            objLeaveType.Id = Convert.ToInt32(id);

            LeaveTypeBL objLeaveTypeBL = new LeaveTypeBL();
            return Json(objLeaveTypeBL.DeleteLeaveType(objLeaveType), JsonRequestBehavior.AllowGet);
            // DataTable dt = objCMSTypeBL.DeleteCMSType(cmsType);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult EditLeaveType(string id)
        {
            LeaveType objLeaveType = new LeaveType();
            objLeaveType.Id = Convert.ToInt32(id);
            LeaveTypeBL objLeaveTypeBL = new LeaveTypeBL();
            return Json(objLeaveTypeBL.LoadLeaveTypeById(objLeaveType), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateLeaveType(FormCollection collection)
        {
            LeaveType leaveType = new LeaveType();
            leaveType.Id=Convert.ToInt32( collection["hdId"]);
            leaveType.Code = collection["Code"];
            leaveType.Name = collection["Name"];
            leaveType.Description = collection["Description"];
            if (collection["chkSalDeduction"] == null)
            {
                leaveType.SalDeduction = 0;
            }
            else if (collection["chkSalDeduction"].ToString() == "on")
            {
                leaveType.SalDeduction = 1;
            }
            if (collection["Status"] == null)
            {
                leaveType.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                leaveType.Status = 1;
            }
            leaveType.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            leaveType.CreatedDate = System.DateTime.Now;
            leaveType.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            leaveType.ModifiedDate = System.DateTime.Now;
            LeaveTypeBL objLeaveTypeBL = new LeaveTypeBL();


            return Json(objLeaveTypeBL.UpdateLeaveType(leaveType), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
    }
}