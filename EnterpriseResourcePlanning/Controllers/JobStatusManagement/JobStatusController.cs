using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using HrisBO;
using HrisBL;

namespace EnterpriseResourcePlanning.Controllers.JobStatusManagement
{
    public class JobStatusController : Controller
    {
        // GET: JobStatus
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10079;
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
        public ActionResult LoadJobStatus()
        {
            JobStatusBL JobStatusBL = new JobStatusBL();
            return Json(JobStatusBL.LoadJobStatus(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadJobStatusById(string id)
        {
            JobStatusBO JobStatusBO = new JobStatusBO();
            JobStatusBO.Id = Convert.ToInt32(id);
            JobStatusBL JobStatusBL = new JobStatusBL();
            return Json(JobStatusBL.LoadJobStatusById(JobStatusBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteJobStatus(string id)
        {
            JobStatusBO JobStatusBO = new JobStatusBO();
            JobStatusBO.Id = Convert.ToInt32(id);
            JobStatusBL JobStatusBL = new JobStatusBL();
            return Json(JobStatusBL.DeleteJobStatus(JobStatusBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveJobStatus(FormCollection collection)
        {
            JobStatusBO JobStatusBO = new JobStatusBO();
            JobStatusBO.Name = collection["Name"];
            JobStatusBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                JobStatusBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                JobStatusBO.Status = 1;
            }
            JobStatusBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            JobStatusBO.CreatedDate = System.DateTime.Now;

            JobStatusBL JobStatusBL = new JobStatusBL();
            return Json(JobStatusBL.SaveJobStatus(JobStatusBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateJobStatus(FormCollection collection)
        {
            JobStatusBO JobStatusBO = new JobStatusBO();
            JobStatusBO.Id = Convert.ToInt32(collection["hdId"]);
            JobStatusBO.Name = collection["Name"];
            JobStatusBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                JobStatusBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                JobStatusBO.Status = 1;
            }
            JobStatusBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            JobStatusBO.ModifiedDate = System.DateTime.Now;

            JobStatusBL JobStatusBL = new JobStatusBL();
            return Json(JobStatusBL.UpdateJobStatus(JobStatusBO), JsonRequestBehavior.AllowGet);
        }
    }
}