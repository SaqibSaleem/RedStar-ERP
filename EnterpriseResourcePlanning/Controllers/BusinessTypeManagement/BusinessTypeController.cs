using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using HrisBL;
using HrisBO;
namespace EnterpriseResourcePlanning.Controllers.BusinessTypeManagement
{
    public class BusinessTypeController : Controller
    {
        // GET: BusinessType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10057;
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
        public ActionResult LoadBusiness()
        {
            BusinessTypeBL businessTypeBL = new BusinessTypeBL();
            return Json(businessTypeBL.LoadBusiness(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadBusinessById(string id)
        {
            BusinessTypeBO businessTypeBO = new BusinessTypeBO();
            businessTypeBO.Id = Convert.ToInt32(id);

            BusinessTypeBL businessTypeBL = new BusinessTypeBL();
            return Json(businessTypeBL.LoadBusinessById(businessTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteBusiness(string id)
        {
            BusinessTypeBO businessTypeBO = new BusinessTypeBO();
            businessTypeBO.Id = Convert.ToInt32(id);

            BusinessTypeBL businessTypeBL = new BusinessTypeBL();
            return Json(businessTypeBL.DeleteBusiness(businessTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveBusiness(FormCollection collection)
        {
            BusinessTypeBO businessTypeBO = new BusinessTypeBO();
            businessTypeBO.BusinessTypeName = collection["BusinessTypeName"];
            businessTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                businessTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                businessTypeBO.Status = 1;
            }
            businessTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            businessTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            businessTypeBO.CreatedDate = System.DateTime.Now;
            businessTypeBO.ModifiedDate = System.DateTime.Now;

            BusinessTypeBL businessTypeBL = new BusinessTypeBL();
            return Json(businessTypeBL.SaveBusiness(businessTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult UpdateBusiness(FormCollection collection)
        {
            BusinessTypeBO businessTypeBO = new BusinessTypeBO();
            businessTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            businessTypeBO.BusinessTypeName = collection["BusinessTypeName"];
            businessTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                businessTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                businessTypeBO.Status = 1;
            }
            businessTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            businessTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            businessTypeBO.CreatedDate = System.DateTime.Now;
            businessTypeBO.ModifiedDate = System.DateTime.Now;

            BusinessTypeBL businessTypeBL = new BusinessTypeBL();
            return Json(businessTypeBL.UpdateBusiness(businessTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}