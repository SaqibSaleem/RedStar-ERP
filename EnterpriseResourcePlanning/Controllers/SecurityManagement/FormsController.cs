using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;

namespace EnterpriseResourcePlanning.Controllers.SecurityManagement
{
    public class FormsController : Controller
    {
        // GET: Forms
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10032;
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
        public ActionResult LoadForm()
        {
            FormBL formBL = new FormBL();
            return Json(formBL.LoadForm(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadFormById(string id)
        {
            FormsBO formsBO = new FormsBO();
            formsBO.Id = Convert.ToInt32(id);
            FormBL formBL = new FormBL();
            return Json(formBL.LoadFormById(formsBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteForm(string id)
        {
            FormsBO formsBO = new FormsBO();
            formsBO.Id = Convert.ToInt32(id);

            FormBL formBL = new FormBL();
            return Json(formBL.DeleteForm(formsBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveForm(FormCollection collection)
        {
            FormsBO formsBO = new FormsBO();
            formsBO.FormName = collection["FormName"];
            formsBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                formsBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                formsBO.Status = 1;
            }
            formsBO.CreatedDate = System.DateTime.Now;

            FormBL formBL = new FormBL();
            return Json(formBL.SaveForm(formsBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateForm(FormCollection collection)
        {
            FormsBO formsBO = new FormsBO();
            formsBO.Id = Convert.ToInt32(collection["hdId"]);
            formsBO.FormName = collection["FormName"];
            formsBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                formsBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                formsBO.Status = 1;
            }
            formsBO.CreatedDate = System.DateTime.Now;
            FormBL formBL = new FormBL();
            return Json(formBL.UpdateForm(formsBO), JsonRequestBehavior.AllowGet);
        }
    }
}