using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ComplaintBO;
using ComplaintBL;
namespace EnterpriseResourcePlanning.Controllers.ComplaintManagement
{
    public class ComplaintDepartmentController : Controller
    {
        // GET: ComplaintDepartment
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10078;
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
            ComplaintDepartmentBL complaintDepartmentBL = new ComplaintDepartmentBL();
            DataSet dtComplaintdepartment = complaintDepartmentBL.LoadActiveComplaintDepartment();
            ViewData["ComplaintDepartment"] = dtComplaintdepartment;
            return View();
        }
        [HttpGet]
        public ActionResult LoadComplaintDepartment()
        {
            ComplaintDepartmentBL ComplaintDepartmentBL = new ComplaintDepartmentBL();
            return Json(ComplaintDepartmentBL.LoadComplaintDepartment(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadComplaintDepartmentById(string id)
        {
            ComplaintDepartmentBO ComplaintDepartmentBO = new ComplaintDepartmentBO();
            ComplaintDepartmentBO.Id = Convert.ToInt32(id);
            ComplaintDepartmentBL ComplaintDepartmentBL = new ComplaintDepartmentBL();
            return Json(ComplaintDepartmentBL.LoadComplaintDepartmentById(ComplaintDepartmentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteComplaintDepartment(string id)
        {
            ComplaintDepartmentBO ComplaintDepartmentBO = new ComplaintDepartmentBO();
            ComplaintDepartmentBO.Id = Convert.ToInt32(id);
            ComplaintDepartmentBL ComplaintDepartmentBL = new ComplaintDepartmentBL();
            return Json(ComplaintDepartmentBL.DeleteComplaintDepartment(ComplaintDepartmentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveComplaintDepartment(FormCollection collection)
        {
            ComplaintDepartmentBO ComplaintDepartmentBO = new ComplaintDepartmentBO();
            ComplaintDepartmentBO.Name = collection["Name"];
            ComplaintDepartmentBO.Code = collection["Code"];
            ComplaintDepartmentBO.Description = collection["Description"];
            ComplaintDepartmentBO.ComplaintTypeId = Convert.ToInt32(collection["ComplaintTypeId"]);
            ComplaintDepartmentBO.ComplaintTypeName = collection["ComplaintTypeName"];
            if (collection["Status"] == null)
            {
                ComplaintDepartmentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ComplaintDepartmentBO.Status = 1;
            }
            ComplaintDepartmentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ComplaintDepartmentBO.CreatedDate = System.DateTime.Now;

            ComplaintDepartmentBL ComplaintDepartmentBL = new ComplaintDepartmentBL();
            return Json(ComplaintDepartmentBL.SaveComplaintDepartment(ComplaintDepartmentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateComplaintDepartment(FormCollection collection)
        {
            ComplaintDepartmentBO ComplaintDepartmentBO = new ComplaintDepartmentBO();
            ComplaintDepartmentBO.Id = Convert.ToInt32(collection["hdId"]);
            ComplaintDepartmentBO.Name = collection["Name"];
            ComplaintDepartmentBO.Code = collection["Code"];
            ComplaintDepartmentBO.Description = collection["Description"];
            ComplaintDepartmentBO.ComplaintTypeId = Convert.ToInt32(collection["ComplaintTypeId"]);
            ComplaintDepartmentBO.ComplaintTypeName = collection["ComplaintTypeName"];
            if (collection["Status"] == null)
            {
                ComplaintDepartmentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ComplaintDepartmentBO.Status = 1;
            }
            ComplaintDepartmentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ComplaintDepartmentBO.ModifiedDate = System.DateTime.Now;

            ComplaintDepartmentBL ComplaintDepartmentBL = new ComplaintDepartmentBL();
            return Json(ComplaintDepartmentBL.UpdateComplaintDepartment(ComplaintDepartmentBO), JsonRequestBehavior.AllowGet);
        }
    }
}