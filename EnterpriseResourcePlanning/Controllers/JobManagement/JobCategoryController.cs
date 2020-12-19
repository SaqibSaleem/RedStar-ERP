using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using JobBO;
using JobBL;
namespace EnterpriseResourcePlanning.Controllers.JobManagement
{
    public class JobCategoryController : Controller
    {
        // GET: JobCategory
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10047;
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
        public ActionResult LoadJobCategory()
        {
            JobCategoryBL jobCategoryBL = new JobCategoryBL();
            return Json(jobCategoryBL.LoadJobCategory(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadJobCategoryById(string id)
        {
            JobCategoryBO jobCategoryBO = new JobCategoryBO();
            jobCategoryBO.Id = Convert.ToInt32(id);

            JobCategoryBL jobCategoryBL = new JobCategoryBL();
            return Json(jobCategoryBL.LoadJobCategoryById(jobCategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult DeleteJobCategory(string id)
        {
            JobCategoryBO jobCategoryBO = new JobCategoryBO();
            jobCategoryBO.Id = Convert.ToInt32(id);

            JobCategoryBL jobCategoryBL = new JobCategoryBL();
            return Json(jobCategoryBL.DeleteJobCategory(jobCategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult SaveJobCategory(FormCollection collection)
        {
            JobCategoryBO JobCategoryBO = new JobCategoryBO();
            JobCategoryBO.Name = collection["Name"];
            JobCategoryBO.Code = collection["Code"];
            JobCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                JobCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                JobCategoryBO.Status = 1;
            }
            JobCategoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            JobCategoryBO.CreatedDate = System.DateTime.Now;

            JobCategoryBL JobCategoryBL = new JobCategoryBL();
            return Json(JobCategoryBL.SaveJobCategory(JobCategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateJobCategory(FormCollection collection)
        {
            JobCategoryBO JobCategoryBO = new JobCategoryBO();
            JobCategoryBO.Id = Convert.ToInt32(collection["hdId"]);
            JobCategoryBO.Name = collection["Name"];
            JobCategoryBO.Code = collection["Code"];
            JobCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                JobCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                JobCategoryBO.Status = 1;
            }
            JobCategoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            JobCategoryBO.ModifiedDate = System.DateTime.Now;

            JobCategoryBL JobCategoryBL = new JobCategoryBL();
            return Json(JobCategoryBL.UpdateJobCategory(JobCategoryBO), JsonRequestBehavior.AllowGet);
        }
    }
}