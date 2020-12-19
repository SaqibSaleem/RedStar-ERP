using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using PayrollBL;
using PayrollBO;
namespace EnterpriseResourcePlanning.Controllers.PayrollManagement.DeductionManagement
{
    public class DeductionController : Controller
    {
        // GET: Deduction
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10022;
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
        public JsonResult LoadData()
        {
            DeductionBL objDeductionBL = new DeductionBL();
            return Json(objDeductionBL.LoadDeduction(), JsonRequestBehavior.AllowGet);
          
        }
        [HttpPost]
        public JsonResult SaveDeduction(FormCollection collection)
        {
            DeductionBO objDeductionBO = new DeductionBO();
          
            objDeductionBO.DeductionCode = collection["Code"];
            objDeductionBO.DeductionName = collection["Name"];
            objDeductionBO.Description = collection["Description"];
            
            if (collection["Status"] == null)
            {
                objDeductionBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objDeductionBO.Status = 1;
            }
            objDeductionBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objDeductionBO.CreatedDate = System.DateTime.Now;
            objDeductionBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objDeductionBO.ModifiedDate = System.DateTime.Now;
            DeductionBL objDeductionBL = new DeductionBL();

            return Json(objDeductionBL.SaveDeduction(objDeductionBO), JsonRequestBehavior.AllowGet);
          
        }
        [HttpGet]
        public JsonResult DeleteDeduction(string id)
        {

            DeductionBO objDeductionBO = new DeductionBO();
            objDeductionBO.Id = Convert.ToInt32(id);

            DeductionBL objDeductionBL = new DeductionBL();
            return Json(objDeductionBL.DeleteDeduction(objDeductionBO), JsonRequestBehavior.AllowGet);
            // DataTable dt = objCMSTypeBL.DeleteCMSType(cmsType);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult EditDeduction(string id)
        {

            DeductionBO objDeductionBO = new DeductionBO();
            objDeductionBO.Id = Convert.ToInt32(id);
            DeductionBL objDeductionBL = new DeductionBL();
            return Json(objDeductionBL.LoadDeductionById(objDeductionBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateDeduction(FormCollection collection)
        {

            DeductionBO objDeductionBO = new DeductionBO();
            objDeductionBO.Id = Convert.ToInt32(collection["hdId"]);
            objDeductionBO.DeductionCode = collection["Code"];
            objDeductionBO.DeductionName = collection["Name"];
            objDeductionBO.Description = collection["Description"];
            
            if (collection["Status"] == null)
            {
                objDeductionBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objDeductionBO.Status = 1;
            }
            objDeductionBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objDeductionBO.CreatedDate = System.DateTime.Now;
            objDeductionBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objDeductionBO.ModifiedDate = System.DateTime.Now;
            DeductionBL objDeductionBL = new DeductionBL();
            return Json(objDeductionBL.UpdateDeduction(objDeductionBO), JsonRequestBehavior.AllowGet);
         
        }
    }
}