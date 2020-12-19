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
namespace EnterpriseResourcePlanning.Controllers.PayrollManagement.AllowanceManagement
{
    public class AllowanceController : Controller
    {
        // GET: Allowance
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10021;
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

            AllowanceBL objAllowanceBL = new AllowanceBL();
            return Json(objAllowanceBL.LoadAllowance(), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult SaveAllowance(FormCollection collection)
        {
            AllowanceBO objAllowanceBO = new AllowanceBO();

            objAllowanceBO.AllowanceCode = collection["Code"];
            objAllowanceBO.AllowanceName = collection["Name"];
            objAllowanceBO.Description = collection["Description"];

            if (collection["Status"] == null)
            {
                objAllowanceBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objAllowanceBO.Status = 1;
            }
            objAllowanceBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objAllowanceBO.CreatedDate = System.DateTime.Now;
            objAllowanceBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objAllowanceBO.ModifiedDate = System.DateTime.Now;
           
            AllowanceBL objAllowanceBL = new AllowanceBL();
            return Json(objAllowanceBL.SaveAllowance(objAllowanceBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public JsonResult DeleteAllowance(string id)
        {

            AllowanceBO objAllowanceBO = new AllowanceBO();
            objAllowanceBO.Id = Convert.ToInt32(id);

            AllowanceBL objAllowanceBL = new AllowanceBL();
            return Json(objAllowanceBL.DeleteAllowance(objAllowanceBO), JsonRequestBehavior.AllowGet);
           
        }
        [HttpGet]
        public JsonResult EditAllowance(string id)
        {

            AllowanceBO objAllowanceBO = new AllowanceBO();
            objAllowanceBO.Id = Convert.ToInt32(id);
            AllowanceBL objAllowanceBL = new AllowanceBL();
            
            return Json(objAllowanceBL.LoadAllowanceById(objAllowanceBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateAllowance(FormCollection collection)
        {

            AllowanceBO objAllowanceBO = new AllowanceBO();
            objAllowanceBO.Id = Convert.ToInt32(collection["hdId"]);
            objAllowanceBO.AllowanceCode = collection["Code"];
            objAllowanceBO.AllowanceName = collection["Name"];
            objAllowanceBO.Description = collection["Description"];

            if (collection["Status"] == null)
            {
                objAllowanceBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objAllowanceBO.Status = 1;
            }
            objAllowanceBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objAllowanceBO.CreatedDate = System.DateTime.Now;
            objAllowanceBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objAllowanceBO.ModifiedDate = System.DateTime.Now;
   
            AllowanceBL objAllowanceBL = new AllowanceBL();
            return Json(objAllowanceBL.UpdateAllowance(objAllowanceBO), JsonRequestBehavior.AllowGet);

        }
    }
}