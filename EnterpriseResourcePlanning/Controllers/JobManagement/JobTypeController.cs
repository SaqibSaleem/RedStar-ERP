using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using JobBL;
using JobBO;
namespace EnterpriseResourcePlanning.Controllers.JobManagement
{
    public class JobTypeController : Controller
    {
        // GET: JobType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10048;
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
        public ActionResult LoadJobType()
        {
            JobTypeBL jobTypeBL = new JobTypeBL();
            return Json(jobTypeBL.LoadJobType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadJobTypeById(string id)
        {
            JobTypeBO jobTypeBO = new JobTypeBO();
            jobTypeBO.Id = Convert.ToInt32(id);
            JobTypeBL jobTypeBL = new JobTypeBL();
            return Json(jobTypeBL.LoadJobTypeById(jobTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteJobType(string id)
        {
            JobTypeBO jobTypeBO = new JobTypeBO();
            jobTypeBO.Id = Convert.ToInt32(id);
            JobTypeBL jobTypeBL = new JobTypeBL();
            return Json(jobTypeBL.DeleteJobType(jobTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveJobType(FormCollection collection)
        {
            JobTypeBO JobTypeBO = new JobTypeBO();
            JobTypeBO.Name = collection["Name"];
            JobTypeBO.Code = collection["Code"];
            JobTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                JobTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                JobTypeBO.Status = 1;
            }
            JobTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            JobTypeBO.CreatedDate = System.DateTime.Now;

            JobTypeBL JobTypeBL = new JobTypeBL();
            return Json(JobTypeBL.SaveJobType(JobTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateJobType(FormCollection collection)
        {
            JobTypeBO JobTypeBO = new JobTypeBO();
            JobTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            JobTypeBO.Name = collection["Name"];
            JobTypeBO.Code = collection["Code"];
            JobTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                JobTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                JobTypeBO.Status = 1;
            }
            JobTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            JobTypeBO.ModifiedDate = System.DateTime.Now;

            JobTypeBL JobTypeBL = new JobTypeBL();
            return Json(JobTypeBL.UpdateJobType(JobTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}