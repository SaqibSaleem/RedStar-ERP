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

namespace EnterpriseResourcePlanning.Controllers.GradeManagement
{
    public class GradeController : Controller
    {
        // GET: Grade
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Grade";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10036;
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
        public ActionResult LoadGrade()
        {
            GradeBL objgradeBL = new GradeBL();
            return Json(objgradeBL.LoadGrade(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveGrade(FormCollection collection)
        {
            GradeBO objgradeBO = new GradeBO();
            objgradeBO.GradeName = collection["GradeName"];
            objgradeBO.CommissionRate = Convert.ToDouble(collection["CommissionRate"]);
            objgradeBO.SalaryFrom = Convert.ToDecimal(collection["SalaryFrom"]);
            objgradeBO.salaryTo = Convert.ToDecimal(collection["salaryTo"]);
            objgradeBO.GradeScale = collection["GradeScale"];
            objgradeBO.Type = collection["Type"];

            objgradeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objgradeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objgradeBO.Status = 1;
            }
            objgradeBO.CreatedDate = System.DateTime.Now;
            objgradeBO.ModifiedDate = System.DateTime.Now;
            objgradeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objgradeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            GradeBL objgradeBL = new GradeBL();
            return Json(objgradeBL.SaveGrade(objgradeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadGradeById(string id)
        {
            GradeBO objgradeBO = new GradeBO();
            objgradeBO.Id = Convert.ToInt32(id);

            GradeBL objgradeBL = new GradeBL();
            return Json(objgradeBL.LoadGradeById(objgradeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteGrade(string id)
        {
            GradeBO objgradeBO = new GradeBO();
            objgradeBO.Id = Convert.ToInt32(id);

            GradeBL objgradeBL = new GradeBL();
            return Json(objgradeBL.DeleteGrade(objgradeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateGrade(FormCollection collection)
        {
            GradeBO objgradeBO = new GradeBO();
            objgradeBO.Id = Convert.ToInt32(collection["hdId"]);
            objgradeBO.GradeName = collection["GradeName"];
            objgradeBO.CommissionRate = Convert.ToDouble(collection["CommissionRate"]);
            objgradeBO.Type = collection["Type"];
            objgradeBO.SalaryFrom = Convert.ToDecimal(collection["SalaryFrom"]);
            objgradeBO.salaryTo = Convert.ToDecimal(collection["salaryTo"]);
            objgradeBO.GradeScale = collection["GradeScale"];
            objgradeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objgradeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objgradeBO.Status = 1;
            }
            objgradeBO.CreatedDate = System.DateTime.Now;
            objgradeBO.ModifiedDate = System.DateTime.Now;
            objgradeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objgradeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            GradeBL objgradeBL = new GradeBL();
            return Json(objgradeBL.UpdateGrade(objgradeBO), JsonRequestBehavior.AllowGet);
        }
    }
}