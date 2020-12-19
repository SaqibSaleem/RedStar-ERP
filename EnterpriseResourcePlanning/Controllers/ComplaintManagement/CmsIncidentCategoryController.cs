using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ComplaintBL;
using ComplaintBO;
using SecurityBO;
using SecurityBL;
using System.Data;
namespace EnterpriseResourcePlanning.Controllers.ComplaintManagement
{
    public class CmsIncidentCategoryController : Controller
    {
        // GET: CmsIncidentCategory
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10052;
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
        public ActionResult LoadCmsIncidentCategory()
        {
            CmsIncidentCategoryBL cmsIncidentCategoryBL = new CmsIncidentCategoryBL();
            return Json(cmsIncidentCategoryBL.LoadCmsIncidentCategory(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadCmsIncidentCategoryById(string id)
        {
            CmsIncidentCategoryBO cmsIncidentCategoryBO = new CmsIncidentCategoryBO();
            cmsIncidentCategoryBO.Id = Convert.ToInt32(id);
            CmsIncidentCategoryBL cmsIncidentCategoryBL = new CmsIncidentCategoryBL();
            return Json(cmsIncidentCategoryBL.LoadCmsIncidentCategoryById(cmsIncidentCategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult DeleteCmsIncidentCategory(string id)
        {
            CmsIncidentCategoryBO cmsIncidentCategoryBO = new CmsIncidentCategoryBO();
            cmsIncidentCategoryBO.Id = Convert.ToInt32(id);
            CmsIncidentCategoryBL cmsIncidentCategoryBL = new CmsIncidentCategoryBL();
            return Json(cmsIncidentCategoryBL.DeleteCmsIncidentCategory(cmsIncidentCategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult SaveCmsIncidentCategory(FormCollection collection)
        {
            CmsIncidentCategoryBO CmsIncidentCategoryBO = new CmsIncidentCategoryBO();
            CmsIncidentCategoryBO.Name = collection["Name"];
            CmsIncidentCategoryBO.Code = collection["Code"];
            CmsIncidentCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CmsIncidentCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CmsIncidentCategoryBO.Status = 1;
            }
            CmsIncidentCategoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            CmsIncidentCategoryBO.CreatedDate = System.DateTime.Now;

            CmsIncidentCategoryBL CmsIncidentCategoryBL = new CmsIncidentCategoryBL();
            return Json(CmsIncidentCategoryBL.SaveCmsIncidentCategory(CmsIncidentCategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCmsIncidentCategory(FormCollection collection)
        {
            CmsIncidentCategoryBO CmsIncidentCategoryBO = new CmsIncidentCategoryBO();
            CmsIncidentCategoryBO.Id = Convert.ToInt32(collection["hdId"]);
            CmsIncidentCategoryBO.Name = collection["Name"];
            CmsIncidentCategoryBO.Code = collection["Code"];
            CmsIncidentCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CmsIncidentCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CmsIncidentCategoryBO.Status = 1;
            }
            CmsIncidentCategoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            CmsIncidentCategoryBO.ModifiedDate = System.DateTime.Now;

            CmsIncidentCategoryBL CmsIncidentCategoryBL = new CmsIncidentCategoryBL();
            return Json(CmsIncidentCategoryBL.UpdateCmsIncidentCategory(CmsIncidentCategoryBO), JsonRequestBehavior.AllowGet);
        }
    }
}