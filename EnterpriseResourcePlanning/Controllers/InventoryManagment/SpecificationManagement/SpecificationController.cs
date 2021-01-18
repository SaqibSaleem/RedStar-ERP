using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using InventoryBL;
using InventoryBO;
namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.SpecificationManagement
{
    public class SpecificationController : Controller
    {
        // GET: Specification
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 90088;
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
        public ActionResult LoadSpecification()
        {
            SpecificationBL SpecificationBL = new SpecificationBL();
            return Json(SpecificationBL.LoadSpecification(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadSpecificationById(string id)
        {
            SpecificationBO SpecificationBO = new SpecificationBO();
            SpecificationBO.Id = Convert.ToInt32(id);
            SpecificationBL SpecificationBL = new SpecificationBL();
            return Json(SpecificationBL.LoadSpecificationById(SpecificationBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteSpecification(string id)
        {
            SpecificationBO SpecificationBO = new SpecificationBO();
            SpecificationBO.Id = Convert.ToInt32(id);
            SpecificationBL SpecificationBL = new SpecificationBL();
            return Json(SpecificationBL.DeleteSpecification(SpecificationBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveSpecification(FormCollection collection)
        {
            SpecificationBO SpecificationBO = new SpecificationBO();
            SpecificationBO.Name = collection["Name"];
            SpecificationBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                SpecificationBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                SpecificationBO.Status = 1;
            }
            SpecificationBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            SpecificationBO.CreatedDate = System.DateTime.Now;

            SpecificationBL SpecificationBL = new SpecificationBL();
            return Json(SpecificationBL.SaveSpecification(SpecificationBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateSpecification(FormCollection collection)
        {
            SpecificationBO SpecificationBO = new SpecificationBO();
            SpecificationBO.Id = Convert.ToInt32(collection["hdId"]);
            SpecificationBO.Name = collection["Name"];
            SpecificationBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                SpecificationBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                SpecificationBO.Status = 1;
            }
            SpecificationBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            SpecificationBO.ModifiedDate = System.DateTime.Now;

            SpecificationBL SpecificationBL = new SpecificationBL();
            return Json(SpecificationBL.UpdateSpecification(SpecificationBO), JsonRequestBehavior.AllowGet);

        }
    }
}
