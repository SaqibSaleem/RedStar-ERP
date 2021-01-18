using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using CmsBO;
using CmsBL;

namespace EnterpriseResourcePlanning.Controllers.CMSManagement
{
    public class FaqController : Controller
    {
        // GET: Faq
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10095;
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
        public ActionResult LoadFaq()
        {
            FaqBL FaqBL = new FaqBL();
            return Json(FaqBL.LoadFaq(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadFaqById(string id)
        {
            FaqBO FaqBO = new FaqBO();
            FaqBO.Id = Convert.ToInt32(id);
            FaqBL FaqBL = new FaqBL();
            return Json(FaqBL.LoadFaqById(FaqBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteFaq(string id)
        {
            FaqBO FaqBO = new FaqBO();
            FaqBO.Id = Convert.ToInt32(id);
            FaqBL FaqBL = new FaqBL();
            return Json(FaqBL.DeleteFaq(FaqBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveFaq(FormCollection collection)
        {
            FaqBO FaqBO = new FaqBO();
            FaqBO.Question = collection["Question"];
            FaqBO.QuestionAnswer = collection["QuestionAnswer"];
            if (collection["Status"] == null)
            {
                FaqBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                FaqBO.Status = 1;
            }
            FaqBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            FaqBO.CreatedDate = System.DateTime.Now;

            FaqBL FaqBL = new FaqBL();
            return Json(FaqBL.SaveFaq(FaqBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateFaq(FormCollection collection)
        {
            FaqBO FaqBO = new FaqBO();
            FaqBO.Id = Convert.ToInt32(collection["hdId"]);
            FaqBO.Question = collection["Question"];
            FaqBO.QuestionAnswer = collection["QuestionAnswer"];
            if (collection["Status"] == null)
            {
                FaqBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                FaqBO.Status = 1;
            }
            FaqBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            FaqBO.ModifiedDate = System.DateTime.Now;

            FaqBL FaqBL = new FaqBL();
            return Json(FaqBL.UpdateFaq(FaqBO), JsonRequestBehavior.AllowGet);

        }
    }
}