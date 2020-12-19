using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ComplaintBL;
using ComplaintBO;
namespace EnterpriseResourcePlanning.Controllers.ComplaintManagement
{
    public class ComplaintNatureController : Controller
    {
        // GET: ComplaintNature
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10072;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataTable dtSecurity = objSecZoneGateBL.LoadSecurityByZoneFormId(objSecZoneGateBO);
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
            }
            return View();
        }

        [HttpGet]
        public ActionResult LoadComplaintNature()
        {
            ComplaintNatureBL objComplaintNatureBL = new ComplaintNatureBL();
            return Json(objComplaintNatureBL.LoadComplaintNature(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveComplaintNature(FormCollection collection)
        {
            ComplaintNatureBO ComplaintNature = new ComplaintNatureBO();
            ComplaintNature.Code = collection["Code"];
            ComplaintNature.Name = collection["Name"];
            ComplaintNature.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ComplaintNature.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ComplaintNature.Status = 1;
            }
            ComplaintNature.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ComplaintNature.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ComplaintNature.CreatedDate = System.DateTime.Now;
            ComplaintNature.ModifiedDate = System.DateTime.Now;

            ComplaintNatureBL ComplaintNatureBL = new ComplaintNatureBL();
            return Json(ComplaintNatureBL.SaveComplaintNature(ComplaintNature), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult LoadComplaintNatureById(string id)
        {
            ComplaintNatureBO ComplaintNature = new ComplaintNatureBO();
            ComplaintNature.Id = Convert.ToInt32(id);

            ComplaintNatureBL ComplaintNatureBL = new ComplaintNatureBL();
            return Json(ComplaintNatureBL.LoadComplaintNatureById(ComplaintNature), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteComplaintNature(string id)
        {
            ComplaintNatureBO ComplaintNature = new ComplaintNatureBO();
            ComplaintNature.Id = Convert.ToInt32(id);

            ComplaintNatureBL ComplaintNatureBL = new ComplaintNatureBL();
            return Json(ComplaintNatureBL.DeleteComplaintNature(ComplaintNature), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateComplaintNature(FormCollection collection)
        {
            ComplaintNatureBO ComplaintNature = new ComplaintNatureBO();
            ComplaintNature.Id = Convert.ToInt32(collection["hdId"]);
            ComplaintNature.Code = collection["Code"];
            ComplaintNature.Name = collection["Name"];
            ComplaintNature.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ComplaintNature.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ComplaintNature.Status = 1;
            }
            ComplaintNature.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ComplaintNature.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ComplaintNature.CreatedDate = System.DateTime.Now;
            ComplaintNature.ModifiedDate = System.DateTime.Now;

            ComplaintNatureBL ComplaintNatureBL = new ComplaintNatureBL();
            return Json(ComplaintNatureBL.UpdateComplaintNature(ComplaintNature), JsonRequestBehavior.AllowGet);
        }
    }
}