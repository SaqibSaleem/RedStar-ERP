using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using LoanBL;
using LoanBO;

namespace EnterpriseResourcePlanning.Controllers.LoanManagement
{
    public class LoanTypeController : Controller
    {
        // GET: LoanType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10067;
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
        public ActionResult LoadLoanType()
        {
            LoanTypeBL LoanTypeBL = new LoanTypeBL();
            return Json(LoanTypeBL.LoadLoanType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadLoanTypeById(string id)
        {
            LoanTypeBO LoanTypeBO = new LoanTypeBO();
            LoanTypeBO.Id = Convert.ToInt32(id);
            LoanTypeBL LoanTypeBL = new LoanTypeBL();
            return Json(LoanTypeBL.LoadLoanTypeById(LoanTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteLoanType(string id)
        {
            LoanTypeBO LoanTypeBO = new LoanTypeBO();
            LoanTypeBO.Id = Convert.ToInt32(id);
            LoanTypeBL LoanTypeBL = new LoanTypeBL();
            return Json(LoanTypeBL.DeleteLoanType(LoanTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveLoanType(FormCollection collection)
        {
            LoanTypeBO LoanTypeBO = new LoanTypeBO();
            LoanTypeBO.Name = collection["Name"];
            LoanTypeBO.Code = collection["Code"];
            LoanTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                LoanTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                LoanTypeBO.Status = 1;
            }
            LoanTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            LoanTypeBO.CreatedDate = System.DateTime.Now;

            LoanTypeBL LoanTypeBL = new LoanTypeBL();
            return Json(LoanTypeBL.SaveLoanType(LoanTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateLoanType(FormCollection collection)
        {
            LoanTypeBO LoanTypeBO = new LoanTypeBO();
            LoanTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            LoanTypeBO.Name = collection["Name"];
            LoanTypeBO.Code = collection["Code"];
            LoanTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                LoanTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                LoanTypeBO.Status = 1;
            }
            LoanTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            LoanTypeBO.ModifiedDate = System.DateTime.Now;

            LoanTypeBL LoanTypeBL = new LoanTypeBL();
            return Json(LoanTypeBL.UpdateLoanType(LoanTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}