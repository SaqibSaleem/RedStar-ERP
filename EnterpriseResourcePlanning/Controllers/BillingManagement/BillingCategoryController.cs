using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using BillingBL;
using BillingBO;
namespace EnterpriseResourcePlanning.Controllers.BillingManagement
{
    public class BillingCategoryController : Controller
    {
        // GET: BillingCategory
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10061;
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
        public ActionResult LoadBillingCategory()
        {
            BillingCategoryBL BillingCategoryBL = new BillingCategoryBL();
            return Json(BillingCategoryBL.LoadBillingCategory(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadBillingCategoryById(string id)
        {
            BillingCategoryBO BillingCategoryBO = new BillingCategoryBO();
            BillingCategoryBO.Id = Convert.ToInt32(id);
            BillingCategoryBL BillingCategoryBL = new BillingCategoryBL();
            return Json(BillingCategoryBL.LoadBillingCategoryById(BillingCategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteBillingCategory(string id)
        {
            BillingCategoryBO BillingCategoryBO = new BillingCategoryBO();
            BillingCategoryBO.Id = Convert.ToInt32(id);
            BillingCategoryBL BillingCategoryBL = new BillingCategoryBL();
            return Json(BillingCategoryBL.DeleteBillingCategory(BillingCategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveBillingCategory(FormCollection collection)
        {
            BillingCategoryBO BillingCategoryBO = new BillingCategoryBO();
            BillingCategoryBO.Name = collection["Name"];
            BillingCategoryBO.Code = collection["Code"];
            BillingCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                BillingCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                BillingCategoryBO.Status = 1;
            }
            BillingCategoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            BillingCategoryBO.CreatedDate = System.DateTime.Now;

            BillingCategoryBL BillingCategoryBL = new BillingCategoryBL();
            return Json(BillingCategoryBL.SaveBillingCategory(BillingCategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateBillingCategory(FormCollection collection)
        {
            BillingCategoryBO BillingCategoryBO = new BillingCategoryBO();
            BillingCategoryBO.Id = Convert.ToInt32(collection["hdId"]);
            BillingCategoryBO.Name = collection["Name"];
            BillingCategoryBO.Code = collection["Code"];
            BillingCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                BillingCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                BillingCategoryBO.Status = 1;
            }
            BillingCategoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            BillingCategoryBO.ModifiedDate = System.DateTime.Now;

            BillingCategoryBL BillingCategoryBL = new BillingCategoryBL();
            return Json(BillingCategoryBL.UpdateBillingCategory(BillingCategoryBO), JsonRequestBehavior.AllowGet);
        }
    }
}