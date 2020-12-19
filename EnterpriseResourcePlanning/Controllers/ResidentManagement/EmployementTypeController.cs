using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ResidentbBO;
using ResidentsBL;
namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class EmployementTypeController : Controller
    {
        // GET: EmployementType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10081;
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

            DataTable dtMaxCode = objSecZoneGateBL.LoadMaxCode(9);
            ViewData["EmploymentTypeCode"] = dtMaxCode;
            return View();
        }
        [HttpGet]
        public ActionResult LoadEmployementType()
        {
            EmployementTypeBL EmployementTypeBL = new EmployementTypeBL();
            return Json(EmployementTypeBL.LoadEmployementType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadEmployementTypeById(string id)
        {
            EmployementTypeBO EmployementTypeBO = new EmployementTypeBO();
            EmployementTypeBO.Id = Convert.ToInt32(id);
            EmployementTypeBL EmployementTypeBL = new EmployementTypeBL();
            return Json(EmployementTypeBL.LoadEmployementTypeById(EmployementTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteEmployementType(string id)
        {
            EmployementTypeBO EmployementTypeBO = new EmployementTypeBO();
            EmployementTypeBO.Id = Convert.ToInt32(id);
            EmployementTypeBL EmployementTypeBL = new EmployementTypeBL();
            return Json(EmployementTypeBL.DeleteEmployementType(EmployementTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveEmployementType(FormCollection collection)
        {
            EmployementTypeBO EmployementTypeBO = new EmployementTypeBO();
            EmployementTypeBO.Name = collection["Name"];
            EmployementTypeBO.Code = collection["Code"];
            EmployementTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                EmployementTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EmployementTypeBO.Status = 1;
            }
            EmployementTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            EmployementTypeBO.CreatedDate = System.DateTime.Now;

            EmployementTypeBL EmployementTypeBL = new EmployementTypeBL();
            return Json(EmployementTypeBL.SaveEmployementType(EmployementTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateEmployementType(FormCollection collection)
        {
            EmployementTypeBO EmployementTypeBO = new EmployementTypeBO();
            EmployementTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            EmployementTypeBO.Name = collection["Name"];
            EmployementTypeBO.Code = collection["Code"];
            EmployementTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                EmployementTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EmployementTypeBO.Status = 1;
            }
            EmployementTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            EmployementTypeBO.ModifiedDate = System.DateTime.Now;

            EmployementTypeBL EmployementTypeBL = new EmployementTypeBL();
            return Json(EmployementTypeBL.UpdateEmployementType(EmployementTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}