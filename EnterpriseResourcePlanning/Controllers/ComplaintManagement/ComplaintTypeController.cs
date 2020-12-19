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
    public class ComplaintTypeController : Controller
    {
        // GET: ComplaintType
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
        [HttpGet]
        public ActionResult LoadComplaintType()
        {
            ComplaintTypeBL ComplaintTypeBL = new ComplaintTypeBL();
            return Json(ComplaintTypeBL.LoadComplaintType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadComplaintTypeById(string id)
        {
            ComplaintTypeBO ComplaintTypeBO = new ComplaintTypeBO();
            ComplaintTypeBO.Id = Convert.ToInt32(id);
            ComplaintTypeBL ComplaintTypeBL = new ComplaintTypeBL();
            return Json(ComplaintTypeBL.LoadComplaintTypeById(ComplaintTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteComplaintType(string id)
        {
            ComplaintTypeBO ComplaintTypeBO = new ComplaintTypeBO();
            ComplaintTypeBO.Id = Convert.ToInt32(id);
            ComplaintTypeBL ComplaintTypeBL = new ComplaintTypeBL();
            return Json(ComplaintTypeBL.DeleteComplaintType(ComplaintTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveComplaintType(FormCollection collection)
        {
            ComplaintTypeBO ComplaintTypeBO = new ComplaintTypeBO();
            ComplaintTypeBO.Name = collection["Name"];
            ComplaintTypeBO.Code = collection["Code"];
            ComplaintTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ComplaintTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ComplaintTypeBO.Status = 1;
            }
            ComplaintTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ComplaintTypeBO.CreatedDate = System.DateTime.Now;

            ComplaintTypeBL ComplaintTypeBL = new ComplaintTypeBL();
            return Json(ComplaintTypeBL.SaveComplaintType(ComplaintTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateComplaintType(FormCollection collection)
        {
            ComplaintTypeBO ComplaintTypeBO = new ComplaintTypeBO();
            ComplaintTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            ComplaintTypeBO.Name = collection["Name"];
            ComplaintTypeBO.Code = collection["Code"];
            ComplaintTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ComplaintTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ComplaintTypeBO.Status = 1;
            }
            ComplaintTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ComplaintTypeBO.ModifiedDate = System.DateTime.Now;

            ComplaintTypeBL ComplaintTypeBL = new ComplaintTypeBL();
            return Json(ComplaintTypeBL.UpdateComplaintType(ComplaintTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}