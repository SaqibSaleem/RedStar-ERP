using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ComplaintBL;
using ComplaintBO;
namespace EnterpriseResourcePlanning.Controllers.ComplaintManagement
{
    public class Cms_incident_Sub_CategoryController : Controller
    {
        // GET: Cms_incident_Sub_Category
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10053;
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
                ViewData["leftmenuTitle"] = dtSecurity.Rows[0]["FormTitle"].ToString();
            }
            CmsIncidentCategoryBL cmsIncidentCategoryBL = new CmsIncidentCategoryBL();
            DataTable dtCmsIncidentCategory = cmsIncidentCategoryBL.LoadCmsIncidentCategories();
            ViewData["IncidentCategory"] = dtCmsIncidentCategory;
            return View();
        }
        [HttpGet]
        public ActionResult LoadIncident_Sub_Category()
        {
            Cms_incident_Sub_CategoryBL Cms_incident_Sub_CategoryBL = new Cms_incident_Sub_CategoryBL();
            return Json(Cms_incident_Sub_CategoryBL.LoadIncident_Sub_Category(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadIncident_Sub_CategoryById(string id)
        {
            Cms_incident_Sub_CategoryBO cms_Incident_Sub_CategoryBO = new Cms_incident_Sub_CategoryBO();
            cms_Incident_Sub_CategoryBO.Id = Convert.ToInt32(id);
            Cms_incident_Sub_CategoryBL cms_Incident_Sub_CategoryBL = new Cms_incident_Sub_CategoryBL();
            return Json(cms_Incident_Sub_CategoryBL.LoadIncident_Sub_CategoryById(cms_Incident_Sub_CategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult DeleteIncident_Sub_Category(string id)
        {
            Cms_incident_Sub_CategoryBO cms_Incident_Sub_CategoryBO = new Cms_incident_Sub_CategoryBO();
            cms_Incident_Sub_CategoryBO.Id = Convert.ToInt32(id);
            Cms_incident_Sub_CategoryBL cms_Incident_Sub_CategoryBL = new Cms_incident_Sub_CategoryBL();
            return Json(cms_Incident_Sub_CategoryBL.DeleteIncident_Sub_Category(cms_Incident_Sub_CategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult SaveIncident_Sub_Category(FormCollection collection)
        {
            Cms_incident_Sub_CategoryBO Cms_incident_Sub_CategoryBO = new Cms_incident_Sub_CategoryBO();
            Cms_incident_Sub_CategoryBO.Code = collection["Code"];
            Cms_incident_Sub_CategoryBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                Cms_incident_Sub_CategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                Cms_incident_Sub_CategoryBO.Status = 1;
            }
            Cms_incident_Sub_CategoryBO.IncidentId = Convert.ToInt32(collection["cmbIncident"]);
            Cms_incident_Sub_CategoryBO.IncidentName = collection["IncidentName"];
            Cms_incident_Sub_CategoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            Cms_incident_Sub_CategoryBO.Description = collection["Description"];
            Cms_incident_Sub_CategoryBO.CreatedDate = System.DateTime.Now;

            Cms_incident_Sub_CategoryBL Cms_incident_Sub_CategoryBL = new Cms_incident_Sub_CategoryBL();
            return Json(Cms_incident_Sub_CategoryBL.SaveIncident_Sub_Category(Cms_incident_Sub_CategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateIncident_Sub_Category(FormCollection collection)
        {
            Cms_incident_Sub_CategoryBO Cms_incident_Sub_CategoryBO = new Cms_incident_Sub_CategoryBO();
            Cms_incident_Sub_CategoryBO.Id = Convert.ToInt32(collection["hdId"]);
            Cms_incident_Sub_CategoryBO.Code = collection["Code"];
            Cms_incident_Sub_CategoryBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                Cms_incident_Sub_CategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                Cms_incident_Sub_CategoryBO.Status = 1;
            }
            Cms_incident_Sub_CategoryBO.Description = collection["Description"];
            Cms_incident_Sub_CategoryBO.IncidentId = Convert.ToInt32(collection["cmbIncident"]);
            Cms_incident_Sub_CategoryBO.IncidentName = collection["IncidentName"];
            Cms_incident_Sub_CategoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            Cms_incident_Sub_CategoryBO.ModifiedDate = System.DateTime.Now;

            Cms_incident_Sub_CategoryBL Cms_incident_Sub_CategoryBL = new Cms_incident_Sub_CategoryBL();
            return Json(Cms_incident_Sub_CategoryBL.UpdateIncident_Sub_Category(Cms_incident_Sub_CategoryBO), JsonRequestBehavior.AllowGet);
        }
    }
}