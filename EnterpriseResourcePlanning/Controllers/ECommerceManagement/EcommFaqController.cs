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

namespace EnterpriseResourcePlanning.Controllers.ECommerceManagement
{
    public class EcommFaqController : Controller
    {
        // GET: EcommFaq
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 140096;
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
            ECommContentBL objECommContentBL = new ECommContentBL();
            DataSet ds = objECommContentBL.LoadECommContentLookup();
            ViewData["EContent"] = ds;

            return View();
        }
        [HttpGet]
        public ActionResult LoadEcommFaq()
        {
            EcommFaqBL EcommFaqBL = new EcommFaqBL();
            return Json(EcommFaqBL.LoadEcommFaq(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadEcommFaqById(string id)
        {
            EcommFaqBO EcommFaqBO = new EcommFaqBO();
            EcommFaqBO.Id = Convert.ToInt32(id);
            EcommFaqBL EcommFaqBL = new EcommFaqBL();
            return Json(EcommFaqBL.LoadEcommFaqById(EcommFaqBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteEcommFaq(string id)
        {
            EcommFaqBO EcommFaqBO = new EcommFaqBO();
            EcommFaqBO.Id = Convert.ToInt32(id);
            EcommFaqBL EcommFaqBL = new EcommFaqBL();
            return Json(EcommFaqBL.DeleteEcommFaq(EcommFaqBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveEcommFaq(FormCollection collection)
        {
            EcommFaqBO EcommFaqBO = new EcommFaqBO();
            EcommFaqBO.Question = collection["Question"];
            EcommFaqBO.QuestionAnswer = collection["QuestionAnswer"];
            if (collection["Status"] == null)
            {
                EcommFaqBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EcommFaqBO.Status = 1;
            }
            EcommFaqBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            EcommFaqBO.CreatedDate = System.DateTime.Now;

            EcommFaqBL EcommFaqBL = new EcommFaqBL();
            return Json(EcommFaqBL.SaveEcommFaq(EcommFaqBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateEcommFaq(FormCollection collection)
        {
            EcommFaqBO EcommFaqBO = new EcommFaqBO();
            EcommFaqBO.Id = Convert.ToInt32(collection["hdId"]);
            EcommFaqBO.Question = collection["Question"];
            EcommFaqBO.QuestionAnswer = collection["QuestionAnswer"];
            if (collection["Status"] == null)
            {
                EcommFaqBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EcommFaqBO.Status = 1;
            }
            EcommFaqBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            EcommFaqBO.ModifiedDate = System.DateTime.Now;

            EcommFaqBL EcommFaqBL = new EcommFaqBL();
            return Json(EcommFaqBL.UpdateEcommFaq(EcommFaqBO), JsonRequestBehavior.AllowGet);

        }
    }
}